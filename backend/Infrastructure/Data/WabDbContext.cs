using Microsoft.EntityFrameworkCore;

namespace WAB.Backend.Infrastructure.Data;

// DbSet<T> akan ditambahkan secara bertahap seiring entity yang di-migrate ke SQL.
// Jangan tambahkan DbSet sebelum skema tabel final disepakati.
public class WabDbContext(DbContextOptions<WabDbContext> options) : DbContext(options)
{
    // Phase 2: DbSet<ServiceTicket> Tickets => akan ditambahkan saat tabel service_tickets siap
    // Phase 2: DbSet<DelegationLog> DelegationLogs => tabel delegation_logs
    // Phase 3: DbSet<RkaTarget> RkaTargets => tabel rka_targets
}
