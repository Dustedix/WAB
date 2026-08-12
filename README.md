# WAB Suzuki Setup Guide

## Prerequisites
- Node.js (v18+)
- .NET SDK (10.0 atau 9.0)
- Git

---

## Setup awal

```bash
# Install dependencies
cd web && npm install && cd ..
cd mobile && npm install && cd ..
```

---

## Cara Menjalankan (macOS)

### Opsi A: Sekaligus Otomatis (Master Launcher)
Jalankan di root project:
```bash
./run-all.sh
```
*(Script ini akan membuka 3 window Terminal baru secara otomatis untuk Backend, Web, dan Mobile).*

---

### Opsi B: Manual per Terminal

Jalankan di 3 tab/window Terminal terpisah:

#### 1. Backend API
```bash
cd backend
dotnet run
```
`http://localhost:5000`

#### 2. Web Dashboard (termasuk TV Display)
```bash
cd web
npm run dev
```
`http://localhost:5173`

#### 3. Mobile App
```bash
cd mobile
npm run dev
```
Scan QR code dengan **Expo Go** (HP/Tablet), atau tekan `i` untuk iOS Simulator / `a` untuk Android Emulator.
