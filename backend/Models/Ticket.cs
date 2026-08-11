namespace WAB.Backend.Models;

public enum ArrivalPurpose
{
    Service,
    Sales,
    BodyRepair,
    SparePart
}

public enum TicketStatus
{
    CheckedIn,
    Inspected,
    AssignedToStall,
    InService,
    PendingAdditionalApproval,
    ServiceCompleted,
    PreHandoverReady,
    HandoverCompleted,
    CheckedOut
}

public enum TicketBroadcastEvent
{
    WorkshopStatusUpdated,
    TicketCompleted
}

public record TicketUpdateResult(ServiceTicket Ticket, TicketBroadcastEvent BroadcastEvent);

public class ServiceTicket
{
    public Guid TicketId { get; set; } = Guid.NewGuid();
    public string TicketNo { get; set; } = string.Empty;
    public string? QueueNumber { get; set; }
    public ArrivalPurpose ArrivalPurpose { get; set; } = ArrivalPurpose.Service;
    public string? SdmsBookingId { get; set; }
    public DateTime? BookingCreatedAt { get; set; }
    public bool IsPriorityBooking { get; set; } = false;
    public int PriorityCallOrder { get; set; } = 0;
    public string LicensePlate { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string CategoryPassComm { get; set; } = "Passenger";
    public string ServiceType { get; set; } = "General Repair";
    public TicketStatus Status { get; set; } = TicketStatus.CheckedIn;
    public int WabStep { get; set; } = 1;

    public string CustomerComplaints { get; set; } = string.Empty;
    public List<InspectionItem> Damages { get; set; } = new();
    public List<ExteriorTextNote> ExteriorTextNotes { get; set; } = new();

    public string? StallName { get; set; }
    public string? TechnicianName { get; set; }
    public string? ForemanRecommendation { get; set; }
    public int ForemanExtraMinutes { get; set; } = 0;
    public DateTime? SaTargetFinishTime { get; set; }
    public DateTime? ForemanEstimatedFinishTime { get; set; }
    public bool IsOverdueWithForemanExtension { get; set; } = false;

    public DateTime CheckInTime { get; set; } = DateTime.UtcNow;
    public DateTime? InspectionTime { get; set; }
    public DateTime? ServiceStartTime { get; set; }
    public DateTime? ServiceFinishTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public string? CustomerSignatureUrl { get; set; }
}

public class InspectionItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int FrameIndex { get; set; }
    public decimal X { get; set; }
    public decimal Y { get; set; }
    public string DamageType { get; set; } = "Scratch";
    public string Severity { get; set; } = "Low";
    public string? Notes { get; set; }
}

public class ExteriorTextNote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Category { get; set; } = "Umum";
    public string Note { get; set; } = string.Empty;
}
