@echo off
setlocal
rem Builds ScriptKiddieShield.exe with the .NET Framework 4.x C# compiler (C# 5, .NET 4.8 runtime, x64).
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" (echo csc.exe not found & exit /b 1)

cd /d "%~dp0"
if not exist bin mkdir bin
"%CSC%" /nologo /target:winexe /platform:x64 /optimize+ /debug- /langversion:5 ^
  /win32manifest:app.manifest /out:bin\ScriptKiddieShield.exe ^
  /reference:System.dll /reference:System.Core.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.ServiceProcess.dll ^
  Program.cs Installer.cs Service.cs Shield.cs Rules.cs Policy.cs PolicyData.cs ProcInfo.cs Native.cs Logger.cs Viewer.cs
if errorlevel 1 exit /b 1
echo Built bin\ScriptKiddieShield.exe
