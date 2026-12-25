@echo off
setlocal
cd /d "%~dp0"
if not exist out mkdir out
if errorlevel 1 exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /platform:x64 /optimize+ /r:System.Web.Extensions.dll /out:out\NyxSensors.exe src\NyxSensors.cs
exit /b %errorlevel%
