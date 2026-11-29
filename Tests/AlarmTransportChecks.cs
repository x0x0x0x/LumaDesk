using System;using System.IO;using System.Linq;using LumaDesk;
class AlarmTransportChecks {
 static void Main(string[] args){string server=args.Length>0?args[0]:"http://127.0.0.1:8765",name="alarm"+Guid.NewGuid().ToString("N").Substring(0,12),password="local-alarm-transport-password";
 var work=CloudApi.Send<CloudSession>(server,"POST","/v1/auth/register",new {username=name,password=password,device_id="work"},null);
 var home=CloudApi.Send<CloudSession>(server,"POST","/v1/auth/login",new {username=name,password=password,device_id="home"},null);
 string root=Path.Combine(Path.GetTempPath(),"alarm-transport-"+Guid.NewGuid());Directory.CreateDirectory(root);try{
 var due=new DateTime(2026,11,20,9,0,0);string key=AlarmOccurrence.Key("recurring-alarm",due),tomorrow=AlarmOccurrence.Key("recurring-alarm",due.AddDays(1));
 var doc=new CloudDocument();doc.items.Add(new CloudEvent{Id="recurring-alarm",Title="Будильник",Kind="alarm",NextLocal="2026-11-21T09:00:00",Days=127,Enabled=true,Snooze=5});
 var saved=CloudApi.Send<CloudSnapshot>(server,"PUT","/v1/sync",new CloudWrite{expected_revision=0,document=doc},work.token);
 var workBox=new AlarmMailbox(Path.Combine(root,"work.json"));var homeBox=new AlarmMailbox(Path.Combine(root,"home.json"));
 var before=CloudApi.Send<AlarmReply>(server,"POST","/v1/alerts/status",new {keys=new[]{key}},home.token);if(before.dismissed.Length!=0)throw new Exception("fresh occurrence already stopped");
 workBox.Dismiss(key);workBox=new AlarmMailbox(Path.Combine(root,"work.json"));var outgoing=workBox.Pending;
 CloudApi.Send<AlarmReply>(server,"POST","/v1/alerts/dismiss",new {keys=outgoing},work.token);workBox.Sent(outgoing);
 var reply=CloudApi.Send<AlarmReply>(server,"POST","/v1/alerts/status",new {keys=new[]{key,tomorrow}},home.token);homeBox.Received(reply.dismissed);
 if(!homeBox.Contains(key)||homeBox.Contains(tomorrow)||homeBox.Pending.Length!=0||workBox.Pending.Length!=0)throw new Exception("cross-device receipt failed");
 var after=CloudApi.Send<CloudSnapshot>(server,"GET","/v1/sync",null,home.token);if(after.revision!=saved.revision||!after.document.items.Single().Enabled)throw new Exception("dismissal changed recurring schedule");
 Console.WriteLine("PASS C# HTTP: work dismiss -> persisted retry queue -> server -> home receipt; no echo; tomorrow enabled; calendar revision unchanged");
 }finally{Directory.Delete(root,true);CloudApi.Send<object>(server,"DELETE","/v1/auth/account",new {password=password},work.token);}}
}
