# WAB Suzuki System PowerShell Master Launcher
Write-Host "========================================================" -ForegroundColor Cyan
Write-Host "          SUZUKI WAB SYSTEM MASTER LAUNCHER              " -ForegroundColor Yellow
Write-Host "========================================================" -ForegroundColor Cyan
Write-Host "Launching 4 Services:" -ForegroundColor White
Write-Host " 1. Backend C# API (Port 5000)" -ForegroundColor Green
Write-Host " 2. Web Dashboard (Port 5173)" -ForegroundColor Green
Write-Host " 3. TV Display Board (Port 5174)" -ForegroundColor Green
Write-Host " 4. Mobile Expo App" -ForegroundColor Green
Write-Host "========================================================" -ForegroundColor Cyan

$scriptDir = $PSScriptRoot

# 1. Backend C# API
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location '$scriptDir\backend'; Write-Host '--- 1. Backend C# API ---' -ForegroundColor Cyan; dotnet run"

# 2. Web Dashboard
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location '$scriptDir\web'; Write-Host '--- 2. Web Dashboard ---' -ForegroundColor Green; npm run dev"

# 3. TV Display
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location '$scriptDir\tv-display'; Write-Host '--- 3. TV Display ---' -ForegroundColor Yellow; npm run dev"

# 4. Mobile Expo App
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location '$scriptDir\mobile'; Write-Host '--- 4. Mobile Expo App ---' -ForegroundColor Magenta; npm run dev"

Write-Host "`nAll 4 services successfully launched in separate windows!" -ForegroundColor Green
