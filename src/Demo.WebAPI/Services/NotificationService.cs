using Demo.Domain.Interface;
using Demo.WebAPI.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Demo.WebAPI.Services;

public class NotificationService(IHubContext<NotificationHub> hubContext) : INotificationService
{
    public Task NotifyAllAsync(string message, CancellationToken cancellationToken = default)
    {
        return hubContext.Clients.All.SendAsync("ReceiveNotification", message, cancellationToken);
    }
}