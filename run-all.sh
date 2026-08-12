#!/bin/bash
# WAB Suzuki System Master Launcher for macOS

echo "========================================================"
echo "          SUZUKI WAB SYSTEM MASTER LAUNCHER (macOS)     "
echo "========================================================"
echo "Launching 3 Services in separate Terminal windows:"
echo " 1. Backend C# API (Port 5000)"
echo " 2. Web Dashboard (Port 5173)"
echo " 3. Mobile Expo App"
echo "========================================================"

SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"

# 1. Backend C# API
osascript -e "tell application \"Terminal\" to do script \"cd '$SCRIPT_DIR/backend' && echo '--- 1. Backend C# API ---' && dotnet run\""

# 2. Web Dashboard
osascript -e "tell application \"Terminal\" to do script \"cd '$SCRIPT_DIR/web' && echo '--- 2. Web Dashboard ---' && npm run dev\""

# 3. Mobile Expo App
osascript -e "tell application \"Terminal\" to do script \"cd '$SCRIPT_DIR/mobile' && echo '--- 3. Mobile Expo App ---' && npm run dev\""

echo ""
echo "Semua 3 service berhasil dijalankan di jendela Terminal terpisah!"
