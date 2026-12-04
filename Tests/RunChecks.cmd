@echo off
setlocal
cd /d "%~dp0.."
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%CSC%" /nologo /out:CloudChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\CloudChecks.cs
if errorlevel 1 exit /b 1
CloudChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:NotesChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\NotesChecks.cs
if errorlevel 1 exit /b 1
NotesChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:PlacementChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll Tests\PlacementChecks.cs
if errorlevel 1 exit /b 1
PlacementChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:TransparencyChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\TransparencyChecks.cs
if errorlevel 1 exit /b 1
TransparencyChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:ThemeChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll Tests\ThemeChecks.cs
if errorlevel 1 exit /b 1
ThemeChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:RefreshChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\RefreshChecks.cs
if errorlevel 1 exit /b 1
RefreshChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:SyncScheduleChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\SyncScheduleChecks.cs
if errorlevel 1 exit /b 1
SyncScheduleChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:DesktopChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\DesktopChecks.cs
if errorlevel 1 exit /b 1
DesktopChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:InteractionChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\InteractionChecks.cs
if errorlevel 1 exit /b 1
InteractionChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:ClockAlignmentChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\ClockAlignmentChecks.cs
if errorlevel 1 exit /b 1
ClockAlignmentChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:NoteHeaderChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\NoteHeaderChecks.cs
if errorlevel 1 exit /b 1
NoteHeaderChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:WidgetButtonChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\WidgetButtonChecks.cs
if errorlevel 1 exit /b 1
WidgetButtonChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:StartupChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\StartupChecks.cs
if errorlevel 1 exit /b 1
StartupChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:ShortcutStartupChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\ShortcutStartupChecks.cs
if errorlevel 1 exit /b 1
ShortcutStartupChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:AlarmChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\AlarmChecks.cs
if errorlevel 1 exit /b 1
AlarmChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:EditorResizeChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\EditorResizeChecks.cs
if errorlevel 1 exit /b 1
EditorResizeChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:CheckboxIsolationChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\CheckboxIsolationChecks.cs
if errorlevel 1 exit /b 1
CheckboxIsolationChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:DialogInteractionChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\DialogInteractionChecks.cs
if errorlevel 1 exit /b 1
DialogInteractionChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:ActionButtonChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\ActionButtonChecks.cs
if errorlevel 1 exit /b 1
ActionButtonChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:PerformanceChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\PerformanceChecks.cs
if errorlevel 1 exit /b 1
PerformanceChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:SurfaceCopyChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\SurfaceCopyChecks.cs
if errorlevel 1 exit /b 1
SurfaceCopyChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:CurrencyChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll /reference:System.Xml.dll Tests\CurrencyChecks.cs
if errorlevel 1 exit /b 1
CurrencyChecks.exe
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:DpiChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll Tests\DpiChecks.cs
if errorlevel 1 exit /b 1
DpiChecks.exe
if errorlevel 1 exit /b 1
if /i not "%~1"=="transport" exit /b 0
"%CSC%" /nologo /out:TransportChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\TransportChecks.cs
if errorlevel 1 exit /b 1
TransportChecks.exe

if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:AlarmTransportChecks.exe /reference:LumaDesk.exe /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll Tests\AlarmTransportChecks.cs
if errorlevel 1 exit /b 1
AlarmTransportChecks.exe
