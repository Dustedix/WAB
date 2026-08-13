# 🐳 Docker Quick Guide for WAB Suzuki

Welcome to Docker! Your project now supports both **Development Mode** (with instant hot-reloading) and **Production / Build Mode** (with compiled assets + Nginx).

---

## 🟢 1. Development Mode (Daily Coding with Hot-Reload)

Use this mode when you are actively writing code. Whenever you save a `.jsx` or `.cs` file, your changes **instantly update in the browser without restarting Docker!**

### Run Command:
```bash
docker compose up
```

* **Web App (Vite Dev Server)**: [`http://localhost:5173`](http://localhost:5173)
* **Backend API (dotnet watch)**: [`http://localhost:5000/swagger`](http://localhost:5000/swagger)

---

## 🔴 2. Production / Build Mode (Nginx & Optimized Build)

Use this mode when you want to test the final production build (`npm run build`) served by Nginx before deploying to servers.

### Run Command:
```bash
docker compose -f docker-compose.prod.yml up --build
```

* **Web App (Nginx Production Server)**: [`http://localhost:5173`](http://localhost:5173)
* **Backend API (Compiled Release)**: [`http://localhost:5000/swagger`](http://localhost:5000/swagger)

---

## 🛑 Useful Docker Commands

| Action | Development Mode | Production Mode |
| :--- | :--- | :--- |
| **Start Services** | `docker compose up` | `docker compose -f docker-compose.prod.yml up --build` |
| **Start in Background** | `docker compose up -d` | `docker compose -f docker-compose.prod.yml up -d` |
| **Stop Services** | `docker compose down` | `docker compose -f docker-compose.prod.yml down` |
| **Re-install Packages** | `docker compose up --build` | `docker compose -f docker-compose.prod.yml up --build` |
| **View Live Logs** | `docker compose logs -f` | `docker compose -f docker-compose.prod.yml logs -f` |
