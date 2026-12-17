@echo off
set "FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
"%FW%\csc.exe" /nologo /noconfig /target:winexe /platform:anycpu /optimize+ /codepage:65001 /out:StartupGuard.exe /r:"%FW%\System.dll" /r:"%FW%\System.Drawing.dll" /r:"%FW%\System.Windows.Forms.dll" /r:"%FW%\System.Xml.dll" StartupGuard.cs
if %errorlevel% equ 0 (
    echo Build succeeded: StartupGuard.exe
) else (
    echo Build failed.
)
pause