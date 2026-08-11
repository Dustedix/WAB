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
cd tv-display && npm install && cd ..
```

---

## Cara Menjalankan

Jalankan di terminal terpisah:

### 1. Backend API
```bash
cd backend
dotnet run
```
`http://localhost:5000`

### 2. Web Dashboard
```bash
cd web
npm run dev
```
`http://localhost:5173`

### 3. TV Display
```bash
cd tv-display
npm run dev
```
`http://localhost:5174`

### 4. Mobile App
```bash
cd mobile
npm run dev
```
Scan QR code dengan **Expo Go** (HP/Tablet), atau tekan `i` untuk iOS Simulator / `a` untuk Android Emulator.
