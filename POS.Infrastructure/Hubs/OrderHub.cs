using Microsoft.AspNetCore.SignalR;

namespace POS.Infrastructure.Hubs;

public class OrderHub : Hub
{
    public async Task JoinOrderGroup(string orderId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Order_{orderId}");
    }
    
    public async Task LeaveOrderGroup(string orderId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Order_{orderId}");
    }
    
    public async Task NotifyOrderUpdate(string orderId, string message)
    {
        await Clients.Group($"Order_{orderId}").SendAsync("ReceiveOrderUpdate", orderId, message);
    }
    
    public async Task BroadcastOrderUpdate(string message)
    {
        await Clients.All.SendAsync("ReceiveOrderUpdate", message);
    }
}
