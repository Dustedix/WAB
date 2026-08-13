# 🐳 Docker Quick Guide for WAB Suzuki

Welcome to Docker! Your project supports both **Development Mode** (with instant hot-reloading) and **Production / Build Mode** (with compiled assets + Nginx).

---

## 🟢 1. Development Mode (Daily Coding with Hot-Reload)

Use this mode when you are actively writing code. Whenever you save a `.jsx` or `.cs` file, your changes **instantly update in the browser without restarting Docker!**

### Run Command:
```bash
docker compose up
```
*(Or run in background mode: `docker compose up -d`)*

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

## 📦 3. How to Add or Update Libraries / Packages

Whenever you want to add a new library or update an existing package version:

### 🌐 For Web Frontend (`web/`)
1. **Option A**: Run `npm install <package-name>@latest` inside the `web/` directory on your Mac.
2. **Option B**: Manually edit version numbers inside `web/package.json`.
3. **Apply to Docker**: Run `docker compose up --build` (Docker detects `package.json` changed and installs the new packages).

### ⚙️ For Backend API (`backend/`)
1. **Option A**: Edit package version numbers inside `backend/WAB.Backend.csproj` (e.g. `<PackageReference Include="..." Version="X.Y.Z" />`).
2. **Option B**: Run `dotnet add package <package-name>` inside the `backend/` directory on your Mac.
3. **Apply to Docker**: Run `docker compose up --build` (Docker restores new NuGet packages automatically).

---

## 🛑 4. Useful Docker Commands

| Action | Development Mode | Production Mode |
| :--- | :--- | :--- |
| **Start Services** | `docker compose up` | `docker compose -f docker-compose.prod.yml up --build` |
| **Start in Background** | `docker compose up -d` | `docker compose -f docker-compose.prod.yml up -d` |
| **Stop Services** | `docker compose down` | `docker compose -f docker-compose.prod.yml down` |
| **Re-install Packages** | `docker compose up --build` | `docker compose -f docker-compose.prod.yml up --build` |
| **View Live Logs** | `docker compose logs -f` | `docker compose -f docker-compose.prod.yml logs -f` |
| **Clean Disk Space** | `docker system prune` | `docker system prune` |
