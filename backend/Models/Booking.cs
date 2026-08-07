namespace WAB.Backend.Models;

public enum UserRole
{
    Security,
    ServiceAdvisor,
    Foreman,
    Admin
}

public class Booking
{
    public string SdmsBookingId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public ArrivalPurpose ArrivalPurpose { get; set; } = ArrivalPurpose.Service;
    public string LicensePlate { get; set; } = string.Empty;
    public string BookingTime { get; set; } = string.Empty;
    public string CategoryPassComm { get; set; } = "Passenger"; 
    public string CustomerPhone { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public bool IsInspected { get; set; }
}
