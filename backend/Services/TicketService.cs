using WAB.Backend.Models;

namespace WAB.Backend.Services;

public class TicketService : ITicketService
{
    private static readonly List<ServiceTicket> _tickets = new();
    private static int _walkInCounter = 0;
    private static int _bookingCounter = 0;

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

    public ServiceTicket CheckIn(CheckInRequest request)
    {
        string? queueNumber = null;
        if (request.ArrivalPurpose == ArrivalPurpose.Service)
        {
            if (!string.IsNullOrEmpty(request.SdmsBookingId))
            {
                queueNumber = request.SdmsBookingId.StartsWith("B-", StringComparison.OrdinalIgnoreCase)
                    ? request.SdmsBookingId.ToUpper()
                    : $"B-{request.SdmsBookingId}";
            }
            else
            {
                _walkInCounter++;
                queueNumber = $"W-{_walkInCounter:D3}";
            }
        }

        var checkInTime = DateTime.UtcNow;
        bool isPriority = false;
        if (!string.IsNullOrEmpty(request.SdmsBookingId))
        {
            if (request.BookingCreatedAt.HasValue)
            {
                isPriority = (checkInTime.Date - request.BookingCreatedAt.Value.Date).TotalDays >= 1;
            }
            else
            {
                // Default fallback: unless marked SAMEDAY/B-004, existing bookings are assumed H-1
                isPriority = request.SdmsBookingId != "B-004" && !request.SdmsBookingId.Contains("SAMEDAY");
            }
        }

        var ticket = new ServiceTicket
        {
            TicketId = Guid.NewGuid(),
            TicketNo = $"TICK-{DateTime.UtcNow:yyMMdd}-{Random.Shared.Next(100, 999)}",
            QueueNumber = queueNumber,
            ArrivalPurpose = request.ArrivalPurpose,
            SdmsBookingId = request.SdmsBookingId,
            BookingCreatedAt = request.BookingCreatedAt,
            IsPriorityBooking = isPriority,
            LicensePlate = request.LicensePlate.ToUpper(),
            CustomerName = "",
            CustomerPhone = "",
            VehicleModel = request.VehicleModel,
            ServiceType = request.ServiceType,
            Status = TicketStatus.CheckedIn,
            CheckInTime = checkInTime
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
            if (!string.IsNullOrEmpty(ticket.SdmsBookingId))
            {
                _bookingCounter++;
                ticket.QueueNumber = $"B-{_bookingCounter:D3}";
            }
            else
            {
                _walkInCounter++;
                ticket.QueueNumber = $"W-{_walkInCounter:D3}";
            }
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

    public TicketUpdateResult? UpdateStatus(WorkshopStatusRequest request)
    {
        var ticket = GetById(request.TicketId);
        if (ticket is null) return null;

        ticket.Status = request.Status;

        if (request.Status == TicketStatus.ServiceCompleted
            || request.Status == TicketStatus.HandoverCompleted
            || request.Status == TicketStatus.CheckedOut)
        {
            ticket.ServiceFinishTime = DateTime.UtcNow;
            return new TicketUpdateResult(ticket, TicketBroadcastEvent.TicketCompleted);
        }

        return new TicketUpdateResult(ticket, TicketBroadcastEvent.WorkshopStatusUpdated);
    }
}
