using System;using System.IO;using System.Linq;using System.Text;using System.Globalization;using System.Collections.Generic;using System.Security.Cryptography;using System.Threading.Tasks;using System.Windows.Forms;
namespace LumaDesk {
public static class AlarmOccurrence {
 public static string Key(string id,DateTime due){using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(id+"|"+due.ToString("yyyy-MM-ddTHH:mm:ss",CultureInfo.InvariantCulture)))).Replace("-","").ToLowerInvariant();}
 // Alert requests need credentials only, never the potentially large sync baseline.
 public static CloudAccount Session(CloudAccount account){return new CloudAccount{Server=account.Server,UserId=account.UserId,ProtectedToken=account.ProtectedToken,DeviceId=account.DeviceId,Username=account.Username};}
 public static string Scope(CloudAccount account){return account==null||account.UserId<=0?null:Key(account.Server+"|"+account.UserId,DateTime.MinValue);}
}
public class AlarmReceipt {public string Key;public DateTime At;public bool Pending;}
// Separate from the document: acknowledgements must never create calendar conflicts.
public class AlarmMailbox {
 readonly string path;public List<AlarmReceipt> Receipts=new List<AlarmReceipt>();
 public AlarmMailbox(string path){this.path=path;try{Receipts=CloudJson.New().Deserialize<List<AlarmReceipt>>(File.ReadAllText(path))??Receipts;}catch{}Receipts=Receipts.Where(r=>r!=null&&!string.IsNullOrEmpty(r.Key)&&r.At>DateTime.UtcNow.AddDays(-30)).GroupBy(r=>r.Key).Select(g=>g.First()).ToList();}
 public bool Contains(string key){return Receipts.Any(r=>r.Key==key);}
 public string[] Pending {get{return Receipts.Where(r=>r.Pending).Select(r=>r.Key).Take(100).ToArray();}}
 public void Dismiss(string key){var r=Receipts.FirstOrDefault(a=>a.Key==key);if(r==null){r=new AlarmReceipt{Key=key,At=DateTime.UtcNow};Receipts.Add(r);}r.Pending=true;Save();}
 public void Received(IEnumerable<string> keys){bool changed=false;foreach(string key in keys)if(!Contains(key)){Receipts.Add(new AlarmReceipt{Key=key,At=DateTime.UtcNow});changed=true;}if(changed)Save();}
 public void Sent(IEnumerable<string> keys){foreach(var r in Receipts.Where(r=>keys.Contains(r.Key)))r.Pending=false;Save();}
 void Save(){CloudJson.Atomic(path,CloudJson.Write(Receipts));}
}
public class AlarmReply {public string[] dismissed=new string[0];}
public class AlarmWatch {public string Key,Scope;public Action Close,Ready;public bool Started,Remote;}
public sealed class AlarmSync:IDisposable {
 readonly List<AlarmWatch> watches=new List<AlarmWatch>();readonly Dictionary<string,AlarmMailbox> boxes=new Dictionary<string,AlarmMailbox>();readonly Timer timer;bool busy,disposed;DateTime next=DateTime.MinValue;int failures;
 public static string Error="",ErrorScope="";
 public static string ConnectionMessage {get{return ErrorScope==AlarmOccurrence.Scope(CloudSync.Account)?Error:"";}}
 public AlarmSync(){timer=new Timer{Interval=1000};timer.Tick+=(s,e)=>Tick();timer.Start();}
 AlarmMailbox Box(string scope){AlarmMailbox box;if(!boxes.TryGetValue(scope,out box)){box=new AlarmMailbox(Path.Combine(Store.Dir,"alarm-receipts",scope+".json"));boxes[scope]=box;}return box;}
 public AlarmWatch Watch(string key,Action close,Action ready){var watch=new AlarmWatch{Key=key,Scope=CloudSync.Connected?AlarmOccurrence.Scope(CloudSync.Account):null,Close=close,Ready=ready};watches.Add(watch);if(watch.Scope==null){watch.Started=true;ready();}else if(Box(watch.Scope).Contains(key)){watch.Remote=true;close();}next=DateTime.MinValue;Tick();return watch;}
 public void Closed(AlarmWatch watch,bool shuttingDown){if(watch==null)return;watches.Remove(watch);if(disposed||shuttingDown||watch.Remote||watch.Scope==null)return;try{Box(watch.Scope).Dismiss(watch.Key);}catch{ErrorScope=watch.Scope;Error="Не удалось сохранить команду остановки.";}next=DateTime.MinValue;Tick();}
 bool Current(CloudAccount account){return !disposed&&CloudSync.Connected&&account.Server==CloudSync.Account.Server&&account.UserId==CloudSync.Account.UserId&&account.ProtectedToken==CloudSync.Account.ProtectedToken;}
 async void Tick(){if(disposed||busy||!CloudSync.Connected||DateTime.UtcNow<next)return;string scope=AlarmOccurrence.Scope(CloudSync.Account);var box=Box(scope);var active=watches.Where(w=>w.Scope==scope).ToArray();var pending=box.Pending;if(active.Length==0&&pending.Length==0)return;var account=AlarmOccurrence.Session(CloudSync.Account);busy=true;try{string token=await Task.Run(()=>CloudSync.Token(account));if(!Current(account))return;
 if(pending.Length>0){await Task.Run(()=>CloudApi.Send<AlarmReply>(account.Server,"POST","/v1/alerts/dismiss",new {keys=pending},token,5000));if(!Current(account))return;box.Sent(pending);}
 foreach(var batch in active.Select(w=>w.Key).Distinct().Select((k,i)=>new {k,i}).GroupBy(x=>x.i/100)){
 var keys=batch.Select(x=>x.k).ToArray();var reply=await Task.Run(()=>CloudApi.Send<AlarmReply>(account.Server,"POST","/v1/alerts/status",new {keys=keys},token,5000));if(!Current(account))return;box.Received((reply.dismissed??new string[0]).Where(k=>keys.Contains(k)));}
 failures=0;ErrorScope=scope;Error="";next=DateTime.UtcNow.AddSeconds(3);
 }catch(CloudApiException e){ErrorScope=scope;Error=e.Code==404?"Обнови сервер для общей остановки будильников.":"Команда остановки ожидает связи с сервером.";next=DateTime.UtcNow.AddSeconds(Math.Min(60,3*Math.Pow(2,Math.Min(++failures,5))));}catch{ErrorScope=scope;Error="Команда остановки ожидает связи с сервером.";next=DateTime.UtcNow.AddSeconds(Math.Min(60,3*Math.Pow(2,Math.Min(++failures,5))));}finally{busy=false;if(Current(account)){foreach(var watch in watches.Where(w=>w.Scope==scope).ToArray()){if(box.Contains(watch.Key)){watch.Remote=true;watch.Close();}else if(!watch.Started){watch.Started=true;watch.Ready();}}}}}
 public void Dispose(){disposed=true;timer.Stop();timer.Dispose();watches.Clear();}
}
}
