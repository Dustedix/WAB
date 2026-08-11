using WAB.Backend.Domain.Interfaces;
using WAB.Backend.Models;

namespace WAB.Backend.Infrastructure.Repositories;

// Implementasi AKTIF saat ini — wraps logic in-memory yang sebelumnya ada di TicketService.
// TicketService masih pegang logic langsung (belum di-wire ke sini) supaya tidak ada risiko
// break behavior. Repository ini disiapkan sebagai stepping stone ke SqlTicketRepository.
public class InMemoryTicketRepository : ITicketRepository
{
    private static readonly List<ServiceTicket> _tickets = new();

    public IReadOnlyList<ServiceTicket> GetAll()
    {
        foreach (var ticket in _tickets)
        {
            if (ticket.SaTargetFinishTime.HasValue
                && DateTime.UtcNow > ticket.SaTargetFinishTime.Value
                && ticket.ForemanExtraMinutes > 0
                && ticket.Status != TicketStatus.ServiceCompleted
                && ticket.Status != TicketStatus.CheckedOut)
            {
                ticket.IsOverdueWithForemanExtension = true;
            }
        }
        return _tickets.AsReadOnly();
    }

    public ServiceTicket? GetById(Guid ticketId)
        => _tickets.FirstOrDefault(t => t.TicketId == ticketId);

    public IReadOnlyList<ServiceTicket> GetByStatus(TicketStatus status)
        => _tickets.Where(t => t.Status == status).ToList().AsReadOnly();

    public void Add(ServiceTicket ticket)
        => _tickets.Add(ticket);

    public void Update(ServiceTicket ticket)
    {
        // In-memory: object reference sudah ter-mutate langsung, tidak perlu replace.
        // SqlTicketRepository akan melakukan EF Core SaveChanges() di sini.
    }
}
