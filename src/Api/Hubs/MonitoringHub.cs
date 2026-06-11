using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Api.Hubs;

[Authorize]
public class MonitoringHub : Hub
{
    private static readonly Dictionary<string, string> _connectedUsers = new();
    private readonly ILogger<MonitoringHub> _logger;

    public MonitoringHub(ILogger<MonitoringHub> logger) => _logger = logger;

    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier ?? Context.ConnectionId;
        var username = Context.User?.Identity?.Name ?? "Anonymous";

        _connectedUsers[Context.ConnectionId] = username;

        _logger.LogInformation("Client connected: {ConnectionId} | User: {Username}", Context.ConnectionId, username);

        await Clients.All.SendAsync("UserConnected", new
        {
            UserId = userId,
            Username = username,
            ConnectedAt = DateTime.UtcNow,
            OnlineCount = _connectedUsers.Count
        });

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var username = _connectedUsers.TryGetValue(Context.ConnectionId, out var name) ? name : "Unknown";
        _connectedUsers.Remove(Context.ConnectionId);

        _logger.LogInformation("Client disconnected: {ConnectionId} | User: {Username}", Context.ConnectionId, username);

        await Clients.All.SendAsync("UserDisconnected", new
        {
            Username = username,
            DisconnectedAt = DateTime.UtcNow,
            OnlineCount = _connectedUsers.Count
        });

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SubscribeToServer(string serverId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"server-{serverId}");
        _logger.LogInformation("Connection {ConnectionId} subscribed to server {ServerId}", Context.ConnectionId, serverId);
    }

    public async Task UnsubscribeFromServer(string serverId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"server-{serverId}");
    }

    public Task<IEnumerable<string>> GetOnlineUsers()
        => Task.FromResult<IEnumerable<string>>(_connectedUsers.Values);
}

public interface IMonitoringHubClient
{
    Task MetricUpdated(object metric);
    Task AlertTriggered(object alert);
    Task ReportReady(object report);
    Task UserConnected(object presence);
    Task UserDisconnected(object presence);
}
