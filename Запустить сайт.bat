@echo off
chcp 65001 >nul
set "ROOT=%~dp0"
if not exist "%ROOT%src\AirlineBooking424.csproj" (
  echo This file was started from inside the ZIP archive.
  echo Extract the entire archive first, then run this file from the extracted folder.
  pause
  exit /b 1
)
cd /d "%ROOT%"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo .NET 9 SDK is missing. Install it and run this file again.
  pause
  exit /b 1
)
dotnet --list-sdks | findstr /r /c:"^9\." >nul
if errorlevel 1 (
  echo .NET SDK 9 is required. Install it and run this file again.
  pause
  exit /b 1
)
dotnet restore "%ROOT%src\AirlineBooking424.csproj"
if errorlevel 1 (
  echo Package restore failed. Check the internet connection and try again.
  pause
  exit /b 1
)
echo Starting the site. Keep this window open. Close it with Ctrl+C.
echo If the app reports a LocalDB error, install SQL Server Express LocalDB.
start "" /b powershell.exe -NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File "%ROOT%open-site.ps1"
dotnet run --no-restore --project "%ROOT%src\AirlineBooking424.csproj" --launch-profile http
if errorlevel 1 pause

