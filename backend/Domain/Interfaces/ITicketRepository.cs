using WAB.Backend.Models;

namespace WAB.Backend.Domain.Interfaces;

// Interface ini mendefinisikan kontrak akses data untuk ServiceTicket.
// TicketService saat ini TIDAK memanggil interface ini — masih pakai in-memory langsung.
// Interface ini disiapkan untuk InMemoryTicketRepository (aktif) dan
// SqlTicketRepository (kerangka — akan diisi setelah skema tabel final).
public interface ITicketRepository
{
    IReadOnlyList<ServiceTicket> GetAll();
    ServiceTicket? GetById(Guid ticketId);
    IReadOnlyList<ServiceTicket> GetByStatus(TicketStatus status);
    void Add(ServiceTicket ticket);
    void Update(ServiceTicket ticket);
}
