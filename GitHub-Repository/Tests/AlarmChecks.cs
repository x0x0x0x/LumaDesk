using System;using System.IO;using System.Linq;using System.Globalization;using LumaDesk;
class AlarmChecks {
 static int n;static void Check(bool value,string name){if(!value)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
 static void Main(){string root=Path.Combine(Path.GetTempPath(),"LumaDesk alarms "+Guid.NewGuid());Directory.CreateDirectory(root);try{
 var due=new DateTime(2026,11,20,7,30,0);string key=AlarmOccurrence.Key("alarm1",due);
 Check(key.Length==64&&key.All(c=>"0123456789abcdef".Contains(c)),"occurrence key is bounded protocol hash");
 CultureInfo.CurrentCulture=new CultureInfo("ar-SA");Check(key==AlarmOccurrence.Key("alarm1",due),"key is independent of Windows culture");
 Check(key!=AlarmOccurrence.Key("alarm1",due.AddDays(1)),"tomorrow recurrence is a separate occurrence");
 Check(key!=AlarmOccurrence.Key("alarm2",due),"different alarm at same time stays active");
 var a=new CloudAccount{Server="https://sync.example.test",UserId=1};var b=new CloudAccount{Server=a.Server,UserId=2};
 Check(AlarmOccurrence.Scope(a)!=AlarmOccurrence.Scope(b),"different accounts have separate queues");b.UserId=1;b.Server="https://other.example.test";Check(AlarmOccurrence.Scope(a)!=AlarmOccurrence.Scope(b),"different servers have separate queues");
 var work=new AlarmMailbox(Path.Combine(root,"work.json"));var home=new AlarmMailbox(Path.Combine(root,"home.json"));
 Check(!work.Contains(key)&&work.Pending.Length==0,"new device has no stop receipt");work.Dismiss(key);Check(work.Contains(key)&&work.Pending.SequenceEqual(new[]{key}),"button dismiss is queued and locally effective");
 work=new AlarmMailbox(Path.Combine(root,"work.json"));Check(work.Pending.SequenceEqual(new[]{key}),"offline stop survives application restart");work.Dismiss(key);Check(work.Receipts.Count==1,"repeated dismissal is idempotent");
 home.Received(work.Pending);work.Sent(work.Pending);Check(home.Contains(key)&&!home.Contains(AlarmOccurrence.Key("alarm1",due.AddDays(1))),"other device stops this occurrence only");Check(home.Pending.Length==0,"remote close does not echo a dismissal");
 Check(new AlarmMailbox(Path.Combine(root,"work.json")).Pending.Length==0,"confirmed delivery leaves persistent queue");
 DateTime modified=File.GetLastWriteTimeUtc(Path.Combine(root,"home.json"));home.Received(new string[0]);Check(modified==File.GetLastWriteTimeUtc(Path.Combine(root,"home.json")),"empty status does not rewrite files");
 home=new AlarmMailbox(Path.Combine(root,"home.json"));Check(home.Contains(key),"receipt prevents ringing again after restart");
 var alarm=new Item{Id="alarm1",Next=due,Days=62,Enabled=true};string before=alarm.NextLocal;home.Received(new[]{key});Check(alarm.Enabled&&alarm.NextLocal==before&&alarm.Days==62,"acknowledgement does not disable recurring schedule");
 }finally{Directory.Delete(root,true);}Console.WriteLine(n+" alarm checks passed");}
}
