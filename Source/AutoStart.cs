using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;
namespace LumaDesk {
public interface IStartupEntry {string Read();void Write(string command);void Remove();}
public class UserStartupEntry:IStartupEntry {
 const string PathName=@"Software\Microsoft\Windows\CurrentVersion\Run";
 public string Read(){using(var key=Registry.CurrentUser.OpenSubKey(PathName))return key==null?null:key.GetValue("LumaDesk",null,RegistryValueOptions.DoNotExpandEnvironmentNames) as string;}
 public void Write(string command){using(var key=Registry.CurrentUser.CreateSubKey(PathName))key.SetValue("LumaDesk",command,RegistryValueKind.String);}
 public void Remove(){using(var key=Registry.CurrentUser.OpenSubKey(PathName,true))if(key!=null)key.DeleteValue("LumaDesk",false);}
}
// WScript.Shell creates the same user shortcut as Explorer; no elevation required.
public interface IStartupShortcut {string Read();void Write(string target,string arguments,string workingDirectory);void Remove();}
public class UserStartupShortcut:IStartupShortcut {
 public static string FileName {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"LumaDesk.lnk");}}
 static object Get(object obj,string name){return obj.GetType().InvokeMember(name,BindingFlags.GetProperty,null,obj,null);}
 static void Set(object obj,string name,string value){obj.GetType().InvokeMember(name,BindingFlags.SetProperty,null,obj,new object[]{value});}
 static void Release(object obj){if(obj!=null&&Marshal.IsComObject(obj))Marshal.FinalReleaseComObject(obj);}
 public string Read(){if(!File.Exists(FileName))return null;object shell=null,link=null;try{shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));link=shell.GetType().InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{FileName});return StartupManager.Quote((string)Get(link,"TargetPath"))+" "+(string)Get(link,"Arguments");}finally{Release(link);Release(shell);}}
 public void Write(string target,string arguments,string workingDirectory){Directory.CreateDirectory(Path.GetDirectoryName(FileName));object shell=null,link=null;try{shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));link=shell.GetType().InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{FileName});Set(link,"TargetPath",target);Set(link,"Arguments",arguments);Set(link,"WorkingDirectory",workingDirectory);Set(link,"Description","LumaDesk — виджеты рабочего стола");link.GetType().InvokeMember("Save",BindingFlags.InvokeMethod,null,link,null);}finally{Release(link);Release(shell);}}
 public void Remove(){if(File.Exists(FileName))File.Delete(FileName);}
}
public class ShortcutStartupEntry:IStartupEntry {
 readonly IStartupShortcut shortcut;readonly IStartupEntry legacy;
 public ShortcutStartupEntry(IStartupShortcut shortcut,IStartupEntry legacy){this.shortcut=shortcut;this.legacy=legacy;}
 public string Read(){return shortcut.Read();}
 public void Write(string command){string target=StartupManager.ExtractPath(command);if(target==null)throw new ArgumentException("Некорректная команда автозапуска.");shortcut.Write(target,"--autostart",Path.GetDirectoryName(target));if(!string.Equals(shortcut.Read(),command,StringComparison.OrdinalIgnoreCase))throw new IOException("Не удалось проверить ярлык автозапуска.");legacy.Remove();}
 public void Remove(){shortcut.Remove();legacy.Remove();}
}
public class StartupStatus {public bool Configured,Valid,Managed;public string Problem="";}
public class StartupManager {
 static readonly object CopyGate=new object();
 readonly string directory;readonly IStartupEntry entry;
 public StartupManager(string directory,IStartupEntry entry){this.directory=Path.GetFullPath(directory);this.entry=entry;}
 public string Executable {get{return Path.Combine(directory,"LumaDesk.exe");}}
 public string Command {get{return Quote(Executable)+" --autostart";}}
 public static string Quote(string path){if(string.IsNullOrWhiteSpace(path)||path.IndexOfAny(new[]{'"','\r','\n'})>=0)throw new ArgumentException("Некорректный путь программы.");return "\""+path+"\"";}
 public static string ExtractPath(string command){if(string.IsNullOrWhiteSpace(command))return null;command=command.Trim();if(command[0]=='"'){int end=command.IndexOf('"',1);if(end<2)return null;string suffix=command.Substring(end+1).Trim();if(suffix!=""&&suffix!="--autostart")return null;return command.Substring(1,end-1);}string plain=command.EndsWith(" --autostart",StringComparison.Ordinal)?command.Substring(0,command.Length-12):command;if(plain.IndexOfAny(new[]{' ','\t','\r','\n','"'})>=0)return null;return plain;}
 static bool SamePath(string a,string b){return string.Equals(Path.GetFullPath(a),Path.GetFullPath(b),StringComparison.OrdinalIgnoreCase);}
 public StartupStatus Status(string source){string value=entry.Read();var status=new StartupStatus{Configured=!string.IsNullOrWhiteSpace(value)};if(!status.Configured)return status;string target=ExtractPath(value);if(string.IsNullOrEmpty(target)||!Path.IsPathRooted(target)||!File.Exists(target)){status.Problem="Автозапуск указывает на отсутствующий или некорректный файл. Включи его заново.";return status;}status.Managed=SamePath(target,Executable);status.Valid=status.Managed||SamePath(target,source);if(!status.Valid)status.Problem="Автозапуск указывает на другую копию LumaDesk. Включи его заново из текущей версии.";return status;}
 static bool EqualFiles(string a,string b){if(!File.Exists(b)||new FileInfo(a).Length!=new FileInfo(b).Length)return false;using(var hash=SHA256.Create())using(var one=File.OpenRead(a))using(var two=File.OpenRead(b)){string x=Convert.ToBase64String(hash.ComputeHash(one));string y=Convert.ToBase64String(hash.ComputeHash(two));return x==y;}}
 static void CopyAtomic(string source,string target){if(SamePath(source,target)||EqualFiles(source,target))return;string temp=target+"."+Guid.NewGuid().ToString("N")+".tmp";try{File.Copy(source,temp);if(!EqualFiles(source,temp))throw new IOException("Копия программы не прошла проверку.");if(File.Exists(target))File.Replace(temp,target,null);else File.Move(temp,target);}finally{if(File.Exists(temp))File.Delete(temp);}}
 public void UpdateCopy(string source){lock(CopyGate){source=Path.GetFullPath(source);if(!File.Exists(source))throw new FileNotFoundException("Не найден файл программы.",source);using(var f=File.OpenRead(source)){if(f.ReadByte()!='M'||f.ReadByte()!='Z')throw new IOException("Выбранный файл не является Windows-программой.");}Directory.CreateDirectory(directory);CopyAtomic(source,Executable);string config=source+".config";if(File.Exists(config))CopyAtomic(config,Executable+".config");string notices=Path.Combine(Path.GetDirectoryName(source),"ThirdPartyNotices.txt");if(File.Exists(notices))CopyAtomic(notices,Path.Combine(directory,"ThirdPartyNotices.txt"));}}
 public void Configure(bool enabled,string source){if(!enabled){entry.Remove();if(!string.IsNullOrEmpty(entry.Read()))throw new IOException("Windows не подтвердила отключение автозапуска.");return;}string command=Command;if(command.Length>260)throw new IOException("Путь автозапуска слишком длинный для Windows.");UpdateCopy(source);if(!string.Equals(entry.Read(),command,StringComparison.OrdinalIgnoreCase))entry.Write(command);if(!string.Equals(entry.Read(),command,StringComparison.OrdinalIgnoreCase)||!Status(source).Valid)throw new IOException("Windows не подтвердила сохранение автозапуска.");}
}
public static class AutoStartService {
 static StartupManager Manager {get{return new StartupManager(Path.Combine(Store.Dir,"App"),new ShortcutStartupEntry(new UserStartupShortcut(),new UserStartupEntry()));}}
 public static StartupStatus Status(){try{return Manager.Status(Application.ExecutablePath);}catch(Exception e){return new StartupStatus{Problem="Не удалось проверить автозапуск: "+e.Message};}}
 public static void Configure(bool enabled){Manager.Configure(enabled,Application.ExecutablePath);if(enabled)new UserStartupEntry().Remove();}
 public static void RefreshCopy(){try{if(Manager.Status(Application.ExecutablePath).Managed)Manager.UpdateCopy(Application.ExecutablePath);}catch{}}
 public static void OpenWindowsSettings(){Process.Start(new ProcessStartInfo("ms-settings:startupapps"){UseShellExecute=true});}
}
}
