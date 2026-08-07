using Microsoft.AspNetCore.Mvc;
using WAB.Backend.Models;

namespace WAB.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private static readonly List<Booking> DummyBookings = new()
    {
        new Booking
        {
            SdmsBookingId = "B-001",
            CustomerName = "Budi Santoso",
            ArrivalPurpose = ArrivalPurpose.Service,
            LicensePlate = "B 1234 ABC",
            BookingTime = "09:00",
            CategoryPassComm = "Passenger",
            CustomerPhone = "081234567890",
            VehicleModel = "Suzuki XL7 Alpha",
            ServiceType = "Periodic Service 10.000 KM",
            IsInspected = false
        },
        new Booking
        {
            SdmsBookingId = "B-002",
            CustomerName = "Siti Rahma",
            ArrivalPurpose = ArrivalPurpose.Service,
            LicensePlate = "B 5678 XYZ",
            BookingTime = "10:30",
            CategoryPassComm = "Passenger",
            CustomerPhone = "089876543210",
            VehicleModel = "Suzuki All New Ertiga",
            ServiceType = "General Repair (AC Cold Problem)",
            IsInspected = false
        },
        new Booking
        {
            SdmsBookingId = "B-003",
            CustomerName = "PT Trans Jaya",
            ArrivalPurpose = ArrivalPurpose.Service,
            LicensePlate = "B 9999 SZK",
            BookingTime = "11:00",
            CategoryPassComm = "Commercial",
            CustomerPhone = "081122334455",
            VehicleModel = "Suzuki Carry Pick Up",
            ServiceType = "Periodic Service 30.000 KM",
            IsInspected = false
        }
    };

    [HttpGet]
    public IActionResult GetBookings()
    {
        return Ok(DummyBookings);
    }
}
