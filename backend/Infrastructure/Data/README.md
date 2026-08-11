# Infrastructure / Data — Database Setup Guide

## Cara Mengisi Connection String Lokal

File `appsettings.Development.json` **TIDAK di-commit ke git** karena berisi kredensial asli.

1. Salin template:
   ```
   copy appsettings.Development.json.example appsettings.Development.json
   ```
2. Edit `appsettings.Development.json` dan isi:
   - `ConnectionStrings.WabDb` → connection string SQL Server WAB lokal kamu
   - `ConnectionStrings.SdmsDb` → isi hanya jika integrasi SDMS sudah aktif; kosongkan jika belum

Contoh format connection string SQL Server:
```
Server=localhost\SQLEXPRESS;Database=WAB_DB;Trusted_Connection=True;TrustServerCertificate=True;
```
atau menggunakan user/password:
```
Server=localhost;Database=WAB_DB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;
```

## Cara Menjalankan Migrasi Pertama Kali

> **Prasyarat**: Pastikan connection string `WabDb` sudah diisi dan SQL Server bisa dijangkau.

```bash
# Dari folder backend/
dotnet ef migrations add InitialCreate --output-dir Infrastructure/Migrations
dotnet ef database update
```

Jika `dotnet ef` belum terpasang:
```bash
dotnet tool install --global dotnet-ef
```

## Catatan Penting

- `appsettings.Development.json` → **JANGAN di-commit**, masuk `.gitignore`
- `appsettings.Development.json.example` → **AMAN di-commit**, template kosong tanpa kredensial
- `appsettings.json` → Berisi placeholder `<SERVER>`, aman di-commit
- Folder `Infrastructure/Migrations/` → **DI-COMMIT** (berisi history migrasi EF Core)

## Status WabDbContext

`WabDbContext` saat ini masih kosong (belum ada `DbSet<T>`).
`DbSet` akan ditambahkan bertahap sesuai entity yang di-migrate di Phase 2.
Lihat `MIGRATION_PLAN.md` di folder ini untuk checklist lengkap.
