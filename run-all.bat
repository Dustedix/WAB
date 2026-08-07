@echo off
title WAB Suzuki System Launcher
echo ========================================================
echo           SUZUKI WAB SYSTEM MASTER LAUNCHER              
echo ========================================================
echo Launching 4 Services in Separate Windows:
echo 1. Backend C# API (Port 5000)
echo 2. Web Dashboard (Port 5173)
echo 3. TV Display Board (Port 5174)
echo 4. Mobile Expo App
echo ========================================================
echo.

:: Start Backend
start "1. Backend API (dotnet)" cmd /k "cd /d %~dp0backend && dotnet run"

:: Start Web Dashboard
start "2. Web Dashboard (Vite)" cmd /k "cd /d %~dp0web && npm run dev"

:: Start TV Display
start "3. TV Display (Vite)" cmd /k "cd /d %~dp0tv-display && npm run dev"

:: Start Mobile App
start "4. Mobile App (Expo)" cmd /k "cd /d %~dp0mobile && npm run dev"

echo All 4 services have been launched in separate terminal windows!
echo Press any key to exit this launcher window...
pause > nul
