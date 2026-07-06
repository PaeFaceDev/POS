using Microsoft.AspNetCore.SignalR;

namespace POS.Infrastructure.Hubs;

public class ProductHub : Hub
{
    public async Task JoinProductGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "Products");
    }
    
    public async Task LeaveProductGroup()
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Products");
    }
    
    public async Task NotifyProductUpdate(string message)
    {
        await Clients.Group("Products").SendAsync("ReceiveProductUpdate", message);
    }
    
    public async Task BroadcastProductUpdate(string message)
    {
        await Clients.All.SendAsync("ReceiveProductUpdate", message);
    }
}
