using Microsoft.AspNetCore.SignalR;
using WAB.Backend.Models;

namespace WAB.Backend.Hubs;

public interface IServiceWorkflowClient
{
    Task vehicleCheckedIn(ServiceTicket ticket);
    Task inspectionUpdated(ServiceTicket ticket);
    Task workshopStatusUpdated(ServiceTicket ticket);
    Task ticketCompleted(ServiceTicket ticket);
}

public class ServiceWorkflowHub : Hub<IServiceWorkflowClient>
{
    public async Task JoinBranchGroup(string branchId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Branch_{branchId}");
    }

    public async Task JoinTVGroup(string branchId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"TV_{branchId}");
    }
}
