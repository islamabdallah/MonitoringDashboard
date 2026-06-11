using Api.Hubs;
using Domain.Events;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace Api.EventHandlers;

public class AlertTriggeredEventHandler : INotificationHandler<AlertTriggeredEvent>
{
    private readonly IHubContext<MonitoringHub> _hubContext;

    public AlertTriggeredEventHandler(IHubContext<MonitoringHub> hubContext) => _hubContext = hubContext;

    public async Task Handle(AlertTriggeredEvent notification, CancellationToken cancellationToken)
    {
        var alert = notification.Alert;
        var server = notification.Server;

        var payload = new
        {
            alert.Id,
            alert.ServerId,
            ServerName = server.Name,
            alert.Title,
            alert.Message,
            Severity = alert.Severity.ToString(),
            alert.MetricValue,
            alert.ThresholdValue,
            alert.TriggeredAt
        };

        await _hubContext.Clients.All.SendAsync("AlertTriggered", payload, cancellationToken);
    }
}
