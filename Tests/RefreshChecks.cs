using System;using System.IO;using System.Reflection;using System.Linq;using LumaDesk;
class RefreshChecks {
 static int count;static void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
 static DateTime start=new DateTime(2026,11,18,15,30,0);
 static string Key(int k,State s,DateTime t,int height=388,string status="OK",int offset=0){return WidgetFrame.Key(k,height,t,start,s,null,status,offset);}
 static void Main(){var state=new State();state.Notes.Add(new Note{Id="note",Title="Note",Body="Original",UpdatedUtc="2026-11-18T12:00:00Z"});
 for(int k=1;k<5;k++)Check(Key(k,state,start)==Key(k,state,start.AddSeconds(1)),"static widget "+k+" ignores one-second timer");
 state.Seconds=true;Check(Key(0,state,start)==Key(0,state,start.AddSeconds(1)),"legacy seconds value cannot trigger per-second frames");state.Seconds=false;Check(Key(0,state,start)==Key(0,state,start.AddSeconds(1)),"minute clock skips identical frame");Check(Key(0,state,start)!=Key(0,state,start.AddMinutes(1)),"minute clock updates at new minute");
 Check(Key(1,state,start)!=Key(1,state,start.AddDays(1)),"calendar updates at midnight");
 string notes=Key(3,state,start);state.Notes[0].Body="New body";Check(notes==Key(3,state,start),"hidden body edit does not repaint title-only note list");state.Notes[0].Title="Renamed";Check(notes!=Key(3,state,start),"new note title repaints");
 Check(Key(3,state,start)!=Key(3,state,start,388,"OK",1),"notes scroll updates frame");
 Check(Key(2,state,start,300)!=Key(2,state,start,478),"weather resize updates frame");Check(Key(2,state,start)!=Key(2,state,start,388,"Offline"),"weather status updates frame");
 string old=Key(3,state,start);state.LightTheme=true;Check(old!=Key(3,state,start),"theme updates cached frames");old=Key(3,state,start);state.Opacity=60;Check(old!=Key(3,state,start),"opacity updates cached frames");
 int uploads=0;string[] previous=new string[5];state.Seconds=true;for(int sec=0;sec<60;sec++)for(int k=0;k<5;k++){string key=Key(k,state,start.AddSeconds(sec));if(key!=previous[k]){uploads++;previous[k]=key;}}Check(uploads==5,"one-minute simulation: one initial frame per widget");
 string directory=Store.Dir;State saved=Store.S;var method=typeof(CloudSync).GetMethod("Apply",BindingFlags.Static|BindingFlags.NonPublic);var callback=typeof(CloudSync).GetField("changed",BindingFlags.Static|BindingFlags.NonPublic);var oldCallback=callback.GetValue(null);Store.Dir=Path.Combine(Path.GetTempPath(),"lumadesk-refresh-"+Guid.NewGuid());int notifications=0;callback.SetValue(null,new Action<bool>(weather=>notifications++));
 try{Store.S=state;var items=Store.S.Items;var collection=Store.S.Notes;var doc=CloudMerge.Capture(state);for(int i=0;i<3;i++)method.Invoke(null,new object[]{doc});Check(notifications==0,"unchanged sync emits no UI notifications");Check(!Directory.Exists(Store.Dir),"unchanged sync does not rewrite settings");Check(ReferenceEquals(items,Store.S.Items)&&ReferenceEquals(collection,Store.S.Notes),"unchanged sync does not replace event or note lists");doc.notes[0].Body="Remote body";method.Invoke(null,new object[]{doc});Check(notifications==1&&Store.S.Notes[0].Body=="Remote body","real remote edit applies and notifies once");method.Invoke(null,new object[]{doc});Check(notifications==1,"repeat of accepted data does not refresh again");}finally{if(Directory.Exists(Store.Dir))Directory.Delete(Store.Dir,true);Store.Dir=directory;Store.S=saved;callback.SetValue(null,oldCallback);}
 Console.WriteLine(count+" refresh checks passed");}
}
