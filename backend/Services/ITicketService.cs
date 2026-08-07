using WAB.Backend.Models;

namespace WAB.Backend.Services;

/// <summary>
/// Contract for all service ticket operations (check-in, WAB form, workshop tracking, check-out).
/// </summary>
public interface ITicketService
{
    IReadOnlyList<ServiceTicket> GetAll();
    ServiceTicket? GetById(Guid ticketId);
    ServiceTicket CheckIn(CheckInRequest request);
    ServiceTicket? CheckOut(Guid ticketId);
    ServiceTicket? ChangePurpose(ChangePurposeRequest request);
    ServiceTicket? SubmitWab(SubmitWabRequest request);
    ServiceTicket? UpdateForemanTracking(ForemanTrackingRequest request);
    ServiceTicket? UpdateStatus(WorkshopStatusRequest request);
}
