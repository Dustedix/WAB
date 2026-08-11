namespace WAB.Backend.Models;

public record CheckInRequest(
    string? SdmsBookingId,
    string LicensePlate,
    string VehicleModel,
    string ServiceType,
    ArrivalPurpose ArrivalPurpose,
    string? CategoryPassComm,
    DateTime? BookingCreatedAt = null
);

public record ChangePurposeRequest(
    Guid TicketId,
    ArrivalPurpose NewPurpose
);

public record SubmitWabRequest(
    Guid TicketId,
    string CustomerName,
    string CustomerPhone,
    string CustomerComplaints,
    List<InspectionItem> Damages,
    List<ExteriorTextNote> ExteriorTextNotes,
    string? CustomerSignatureUrl
);

public record ForemanTrackingRequest(
    Guid TicketId,
    string StallName,
    string TechnicianName,
    string ForemanRecommendation,
    int AddExtraMinutes
);

public record WorkshopStatusRequest(
    Guid TicketId,
    TicketStatus Status
);
