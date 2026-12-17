A lightweight, standalone Windows startup monitor written in a single C# file.  
Built on native event-driven WinAPI watchers — zero background polling, zero idle disk I/O, and no external dependencies.

# StartupGuard
## Features

- **Purely Event-Driven:** Uses `RegNotifyChangeKeyValue` on a dedicated waiting thread and `FileSystemWatcher` (`ReadDirectoryChangesW`) for folders. Sleeps at 0% CPU until Windows actually signals a change.
- **Smart Registry Fallback:** If a monitored registry key (such as `Policies\Explorer\Run`) does not exist yet, StartupGuard automatically watches its nearest existing parent and rebinds once the key is created.
- **Instant Alerts & One-Click Removal:** Shows a topmost popup when a new startup entry is added or an existing one is modified, with a **Delete entry** action (requests UAC elevation only when needed for `HKLM`, All Users Startup, or Scheduled Tasks).
- **Modern Windows 11 UI:** Automatically follows the system dark/light theme (`AppsUseLightTheme`), supports Per-Monitor V2 DPI scaling, dark title bars, rounded corners, and a custom dark/light tray menu.
- **Adaptive Monochrome Tray Icon:** Matches the taskbar theme (`SystemUsesLightTheme`) and displays a red alert dot when a change is pending review.
- **Zero Dependencies:** Compiles directly with the built-in Windows .NET Framework 4.x compiler (`csc.exe`) — no Visual Studio or NuGet packages required.


<img width="649" height="458" alt="image" src="https://github.com/user-attachments/assets/37374de3-d291-49f4-b517-2f0415f48086" />


## Monitored Locations

**Registry (64-bit view):**
- `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`
- `HKCU\Software\Microsoft\Windows\CurrentVersion\RunOnce`
- `HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer\Run`
- `HKLM\Software\Microsoft\Windows\CurrentVersion\Run`
- `HKLM\Software\Microsoft\Windows\CurrentVersion\RunOnce`
- `HKLM\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer\Run`
- `HKLM\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run`
- `HKLM\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\RunOnce`

**Folders & Tasks:**
- Current User Startup folder (`shell:startup`)
- All Users Startup folder (`shell:common startup`)
- Task Scheduler root (`%WINDIR%\System32\Tasks`, excluding the `\Microsoft\` subfolder)

## Build from Source

No SDK installation is required on Windows 10/11. Run `build.bat` or execute in PowerShell:

```powershell
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
& "$fw\csc.exe" /nologo /noconfig /target:winexe /platform:anycpu /optimize+ /codepage:65001 /out:StartupGuard.exe /r:"$fw\System.dll" /r:"$fw\System.Drawing.dll" /r:"$fw\System.Windows.Forms.dll" /r:"$fw\System.Xml.dll" StartupGuard.cs
```

*(Optional: add `/win32icon:StartupGuard.ico` to embed a custom executable icon.)*

## Usage

1. Download `StartupGuard.exe` from [Releases](../../releases) or build it from source.
2. Run `StartupGuard.exe` — a monochrome shield icon will appear in the system tray.
3. **Double-click** the tray icon (or right-click → **WinAPI watchers status**) to inspect active registry and folder watchers.
4. To launch automatically with Windows, place a shortcut to `StartupGuard.exe` in `shell:startup` (`Win + R` → `shell:startup`).

### Quick Test

Add a harmless test entry to verify instant detection:

```cmd
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v "TestGuard" /d "notepad.exe" /f
```

Click **Delete entry** in the popup to remove it cleanly.

## Requirements

- Windows 10 or Windows 11 (x64 / x86)
- .NET Framework 4.x (pre-installed on Windows 10/11)

## License

MIT
