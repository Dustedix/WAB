using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using WAB.Backend.Hubs;
using WAB.Backend.Models;
using WAB.Backend.Services;

namespace WAB.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IHubContext<ServiceWorkflowHub, IServiceWorkflowClient> _hubContext;

    public TicketsController(
        ITicketService ticketService,
        IHubContext<ServiceWorkflowHub, IServiceWorkflowClient> hubContext)
    {
        _ticketService = ticketService;
        _hubContext = hubContext;
    }

    [HttpGet]
    public IActionResult GetTickets()
        => Ok(_ticketService.GetAll());

    [HttpPost("/api/checkin")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInRequest request)
    {
        var ticket = _ticketService.CheckIn(request);
        await _hubContext.Clients.All.vehicleCheckedIn(ticket);
        return Ok(ticket);
    }

    [HttpPost("/api/security/checkout")]
    public async Task<IActionResult> CheckOut([FromBody] Dictionary<string, Guid> request)
    {
        if (!request.TryGetValue("ticketId", out var ticketId))
            return BadRequest(new { Message = "ticketId is required" });

        var ticket = _ticketService.CheckOut(ticketId);
        if (ticket is null) return NotFound(new { Message = "Ticket not found" });

        await _hubContext.Clients.All.ticketCompleted(ticket);
        return Ok(ticket);
    }

    [HttpPut("/api/tickets/purpose")]
    public async Task<IActionResult> ChangePurpose([FromBody] ChangePurposeRequest request)
    {
        var ticket = _ticketService.ChangePurpose(request);
        if (ticket is null) return NotFound(new { Message = "Ticket not found" });

        await _hubContext.Clients.All.workshopStatusUpdated(ticket);
        return Ok(ticket);
    }

    [HttpPost("/api/tickets/wab")]
    public async Task<IActionResult> SubmitWab([FromBody] SubmitWabRequest request)
    {
        var ticket = _ticketService.SubmitWab(request);
        if (ticket is null) return NotFound(new { Message = "Ticket not found or not a Service arrival" });

        await _hubContext.Clients.All.inspectionUpdated(ticket);
        return Ok(ticket);
    }

    [HttpPut("/api/tickets/foreman-tracking")]
    public async Task<IActionResult> UpdateForemanTracking([FromBody] ForemanTrackingRequest request)
    {
        var ticket = _ticketService.UpdateForemanTracking(request);
        if (ticket is null) return NotFound(new { Message = "Ticket not found" });

        await _hubContext.Clients.All.workshopStatusUpdated(ticket);
        return Ok(ticket);
    }

    [HttpPost("/api/workshop/status")]
    public async Task<IActionResult> UpdateStatus([FromBody] WorkshopStatusRequest request)
    {
        var ticket = _ticketService.UpdateStatus(request);
        if (ticket is null) return NotFound(new { Message = "Ticket not found" });

        if (request.Status is TicketStatus.ServiceCompleted
            or TicketStatus.HandoverCompleted
            or TicketStatus.CheckedOut)
            await _hubContext.Clients.All.ticketCompleted(ticket);
        else
            await _hubContext.Clients.All.workshopStatusUpdated(ticket);

        return Ok(ticket);
    }
}
