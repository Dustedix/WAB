using WAB.Backend.Domain.Interfaces;
using WAB.Backend.Models;

namespace WAB.Backend.Infrastructure.Repositories;

// KERANGKA KOSONG — belum diregistrasikan di Program.cs.
// Akan diisi setelah skema tabel service_tickets di SQL Server final dan disetujui.
// Gunakan EF Core ExecuteSqlRaw / FromSqlRaw untuk panggil stored procedure.
public class SqlTicketRepository : ITicketRepository
{
    public IReadOnlyList<ServiceTicket> GetAll()
        => throw new NotImplementedException("Phase 2: implementasikan via sp_GetOrderedCheckInQueue");

    public ServiceTicket? GetById(Guid ticketId)
        => throw new NotImplementedException("Phase 2: implementasikan via direct query atau SP");

    public IReadOnlyList<ServiceTicket> GetByStatus(TicketStatus status)
        => throw new NotImplementedException("Phase 2: implementasikan via query dengan filter status");

    public void Add(ServiceTicket ticket)
        => throw new NotImplementedException("Phase 2: implementasikan via sp_CheckInVehicle");

    public void Update(ServiceTicket ticket)
        => throw new NotImplementedException("Phase 2: implementasikan via sp_UpdateTicketStatus");
}
