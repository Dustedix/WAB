using WAB.Backend.Models;

namespace WAB.Backend.Services;

public interface ITicketService
{
    IReadOnlyList<ServiceTicket> GetAll();
    ServiceTicket? GetById(Guid ticketId);
    ServiceTicket CheckIn(CheckInRequest request);
    ServiceTicket? CheckOut(Guid ticketId);
    ServiceTicket? ChangePurpose(ChangePurposeRequest request);
    ServiceTicket? SubmitWab(SubmitWabRequest request);
    ServiceTicket? UpdateForemanTracking(ForemanTrackingRequest request);
    TicketUpdateResult? UpdateStatus(WorkshopStatusRequest request);
}
