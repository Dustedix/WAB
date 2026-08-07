using WAB.Backend.Models;

namespace WAB.Backend.Services;

/// <summary>
/// In-memory implementation of ITicketService.
/// All business logic for the service ticket lifecycle lives here.
/// </summary>
public class TicketService : ITicketService
{
    private static readonly List<ServiceTicket> _tickets = new();
    private static int _queueCounter = 0;

    public IReadOnlyList<ServiceTicket> GetAll()
    {
        // Mark overdue tickets before returning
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

    public ServiceTicket CheckIn(CheckInRequest request)
    {
        string? queueNumber = null;
        if (request.ArrivalPurpose == ArrivalPurpose.Service)
        {
            _queueCounter++;
            queueNumber = $"W-{_queueCounter:D3}";
        }

        var ticket = new ServiceTicket
        {
            TicketId = Guid.NewGuid(),
            TicketNo = $"TICK-{DateTime.UtcNow:yyMMdd}-{Random.Shared.Next(100, 999)}",
            QueueNumber = queueNumber,
            ArrivalPurpose = request.ArrivalPurpose,
            SdmsBookingId = request.SdmsBookingId,
            LicensePlate = request.LicensePlate.ToUpper(),
            CustomerName = "Diisi oleh SA di WAB",
            CustomerPhone = "-",
            VehicleModel = request.VehicleModel,
            ServiceType = request.ServiceType,
            Status = TicketStatus.CheckedIn,
            CheckInTime = DateTime.UtcNow
        };

        _tickets.Add(ticket);
        return ticket;
    }

    public ServiceTicket? CheckOut(Guid ticketId)
    {
        var ticket = GetById(ticketId);
        if (ticket is null) return null;

        ticket.Status = TicketStatus.CheckedOut;
        ticket.CheckOutTime = DateTime.UtcNow;
        return ticket;
    }

    public ServiceTicket? ChangePurpose(ChangePurposeRequest request)
    {
        var ticket = GetById(request.TicketId);
        if (ticket is null) return null;

        ticket.ArrivalPurpose = request.NewPurpose;

        if (request.NewPurpose == ArrivalPurpose.Service && string.IsNullOrEmpty(ticket.QueueNumber))
        {
            _queueCounter++;
            ticket.QueueNumber = $"W-{_queueCounter:D3}";
        }

        return ticket;
    }

    public ServiceTicket? SubmitWab(SubmitWabRequest request)
    {
        var ticket = GetById(request.TicketId);
        if (ticket is null) return null;

        if (ticket.ArrivalPurpose != ArrivalPurpose.Service) return null;

        ticket.Status = TicketStatus.Inspected;
        ticket.WabStep = 5;
        ticket.InspectionTime = DateTime.UtcNow;
        ticket.CustomerName = request.CustomerName;
        ticket.CustomerPhone = request.CustomerPhone;
        ticket.CustomerComplaints = request.CustomerComplaints;
        ticket.Damages = request.Damages;
        ticket.ExteriorTextNotes = request.ExteriorTextNotes;
        ticket.CustomerSignatureUrl = request.CustomerSignatureUrl;
        ticket.SaTargetFinishTime = DateTime.UtcNow.AddMinutes(1);
        ticket.ForemanEstimatedFinishTime = ticket.SaTargetFinishTime;

        return ticket;
    }

    public ServiceTicket? UpdateForemanTracking(ForemanTrackingRequest request)
    {
        var ticket = GetById(request.TicketId);
        if (ticket is null) return null;

        ticket.StallName = request.StallName;
        ticket.TechnicianName = request.TechnicianName;
        ticket.ForemanRecommendation = request.ForemanRecommendation;
        ticket.ForemanExtraMinutes += request.AddExtraMinutes;

        if (ticket.ForemanEstimatedFinishTime.HasValue)
            ticket.ForemanEstimatedFinishTime = ticket.ForemanEstimatedFinishTime.Value.AddMinutes(request.AddExtraMinutes);
        else if (ticket.SaTargetFinishTime.HasValue)
            ticket.ForemanEstimatedFinishTime = ticket.SaTargetFinishTime.Value.AddMinutes(request.AddExtraMinutes);

        ticket.Status = TicketStatus.InService;
        ticket.ServiceStartTime ??= DateTime.UtcNow;

        return ticket;
    }

    public ServiceTicket? UpdateStatus(WorkshopStatusRequest request)
    {
        var ticket = GetById(request.TicketId);
        if (ticket is null) return null;

        ticket.Status = request.Status;

        if (request.Status == TicketStatus.ServiceCompleted
            || request.Status == TicketStatus.HandoverCompleted
            || request.Status == TicketStatus.CheckedOut)
        {
            ticket.ServiceFinishTime = DateTime.UtcNow;
        }

        return ticket;
    }
}
