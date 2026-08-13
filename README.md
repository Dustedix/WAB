# 🚗 WAB Suzuki Setup & Developer Guide

**WAB (Workshop Application Board)** is a digital service workflow management system for Suzuki Authorized Service Centers, featuring real-time SignalR WebSocket updates, Web Dashboard, TV Display, and Mobile App.

---

## 🛠️ Prerequisites

* [Docker Desktop](https://www.docker.com/products/docker-desktop/) *(Recommended)*
* Node.js (v18+) *(For local non-Docker development)*
* .NET 10.0 SDK *(For local non-Docker backend development)*

---

## 🚀 How to Run the Application

### 🐳 Option A: Using Docker (Recommended - Fastest & Easiest)

Make sure **Docker Desktop** is open and running, then run in the project root:

```bash
# Development Mode (with instant hot-reloading for web & backend)
docker compose up
```

- 🌐 **Web Dashboard & TV Display**: [`http://localhost:5173`](http://localhost:5173)
- ⚙️ **Backend API & Swagger**: [`http://localhost:5000/swagger`](http://localhost:5000/swagger)

> 📘 **Full Docker Documentation**: See [`DOCKER_GUIDE.md`](DOCKER_GUIDE.md) for production builds, package installation, and container management.

---

### 💻 Option B: Automatic Master Launcher (macOS Native)

Run in project root:
```bash
./run-all.sh
```
*(Opens 3 separate Terminal windows automatically for Backend, Web, and Mobile).*

---

### 🔧 Option C: Manual Execution (Tab-by-Tab)

#### 1. Backend API (.NET 10)
```bash
cd backend
dotnet run
```
`http://localhost:5000`

#### 2. Web Dashboard (React + Vite)
```bash
cd web
npm install
npm run dev
```
`http://localhost:5173`

#### 3. Mobile App (React Native / Expo)
```bash
cd mobile
npm install
npm run dev
```
Scan the QR code with **Expo Go** (Android/iOS) or press `i` for iOS Simulator / `a` for Android Emulator.

---

## 📄 Additional Documentation
* [🐳 Docker Quick Guide](DOCKER_GUIDE.md)
* [📡 Web API Endpoints & SDMS Skema](web/src/pages/services/wab/API_ENDPOINTS.md)
