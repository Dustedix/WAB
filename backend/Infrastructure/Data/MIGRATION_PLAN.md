# WAB Database Migration Plan — In-Memory → SQL Server

## Status Keseluruhan

Saat ini backend WAB menggunakan **in-memory storage** (`List<ServiceTicket>` statis di `TicketService`).
Dokumen ini adalah checklist bertahap migrasi ke SQL Server, mengikuti rencana integrasi SDMS di AGENTS.md Bagian 6.

---

## Phase 1 — Scaffolding & Infrastruktur ✅ [DONE - Sesi Ini]

- [x] Package EF Core SqlServer + Design ditambahkan ke `.csproj`
- [x] `WabDbContext` dibuat (kosong, siap diisi DbSet bertahap)
- [x] `DbConnectionOptions` — strongly-typed configuration
- [x] `appsettings.json` — slot `WabDb` dan `SdmsDb` ditambahkan (placeholder, tanpa kredensial)
- [x] `appsettings.Development.json.example` — template aman untuk di-commit
- [x] `appsettings.Development.json` masuk `.gitignore`
- [x] `Program.cs` — `WabDbContext` diregistrasikan secara kondisional
- [x] `ITicketRepository` — interface kontrak data access
- [x] `IBookingRepository` — interface persiapan integrasi SDMS
- [x] `InMemoryTicketRepository` — implementasi aktif (wrap logic in-memory yang sudah ada)
- [x] `SqlTicketRepository` — kerangka kosong (`NotImplementedException`)
- [x] Kerangka 7 file SP sisi WAB dibuat di `StoredProcedures/`
- [x] Spesifikasi 3 SP sisi SDMS dibuat sebagai dokumen diskusi (`spec_*.sql`)
- [x] `README.md` panduan setup koneksi lokal

**Belum diubah (sengaja):**
- `TicketService.cs` — masih pakai in-memory langsung, belum di-wire ke repository

---

## Phase 2 — Migrasi Entitas Utama ke SQL 🔲 [TODO]

> **Prasyarat**: Skema tabel final sudah disepakati, SQL Server instance tersedia.

- [ ] Finalisasi skema tabel `service_tickets` (nama kolom, tipe data, index)
  - Perlu konfirmasi: apakah `damages` dan `exterior_text_notes` disimpan sebagai JSON column atau tabel relasi terpisah?
- [ ] Tambah `DbSet<ServiceTicket> Tickets` ke `WabDbContext`
- [ ] Jalankan `dotnet ef migrations add InitialCreate`
- [ ] Isi implementasi `SqlTicketRepository` (ganti `NotImplementedException`)
- [ ] Implementasi SP WAB yang sudah dibuat kerangkanya (mulai dari `sp_CheckInVehicle` dan `sp_UpdateTicketStatus`)
- [ ] Wire `TicketService` untuk memanggil `ITicketRepository` (ganti akses `_tickets` langsung)
- [ ] Switch registrasi di `Program.cs`: `InMemoryTicketRepository` → `SqlTicketRepository`
- [ ] Buat tabel `delegation_logs` + implementasi `sp_InsertDelegationLog`

---

## Phase 3 — Integrasi SDMS & Modul Lanjutan 🔲 [TODO]

> **Prasyarat**: Kontak dengan tim SDMS, SP SDMS sudah disetujui, akses linked server atau API SDMS tersedia.

- [ ] Konfirmasi nama & parameter SP SDMS bersama tim SDMS (gunakan `spec_*.sql` sebagai dokumen diskusi)
- [ ] Implementasi `IBookingRepository` — memanggil SP SDMS untuk daftar booking
- [ ] Integrasi login via `sp_ValidateUserLogin` SDMS → WAB generate JWT sendiri
- [ ] Tabel `rka_targets` + `sp_UpsertRkaTarget` + `sp_GetRkaMonthlyPerformance`
- [ ] View `vw_rka_monthly_performance` — kalkulasi otomatis rasio pencapaian RKA
- [ ] `dealer_code` INDEX di semua tabel transaksi (wajib untuk multi-tenancy)

---

## Keputusan yang Masih Perlu Dikonfirmasi

Lihat bagian "Open Questions" di bawah untuk daftar keputusan yang harus diambil sebelum Phase 2 bisa dimulai.

### Open Questions

1. **SQL Server vs PostgreSQL?** — `AGENTS.md` menyebut SQL Server (integrasi SDMS). Jika tidak ada perubahan, tetap SQL Server.
2. **Kolom `damages` di `service_tickets`** — JSON column (lebih simpel) atau tabel relasi `inspection_items` terpisah (lebih relasional)?
3. **Apakah SDMS perlu diupdate saat check-in?** — Lihat `spec_sp_MarkBookingCheckedIn.sql` untuk detail pertanyaan ke tim SDMS.
4. **Nama kolom SQL** — `snake_case` (sesuai AGENTS.md) sudah ditetapkan; perlu konfirmasi nama tabel final (`service_tickets` vs `wab_tickets` dst).
5. **`dealer_code` sumber dari mana?** — Dari JWT claim setelah login? Atau diinput manual? Perlu dikonfirmasi sebelum implementasi multi-tenancy di Phase 2.
