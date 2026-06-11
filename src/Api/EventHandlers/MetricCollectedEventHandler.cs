using Api.Hubs;
using Domain.Events;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace Api.EventHandlers;

public class MetricCollectedEventHandler : INotificationHandler<MetricCollectedEvent>
{
    private readonly IHubContext<MonitoringHub> _hubContext;

    public MetricCollectedEventHandler(IHubContext<MonitoringHub> hubContext) => _hubContext = hubContext;

    public async Task Handle(MetricCollectedEvent notification, CancellationToken cancellationToken)
    {
        var metric = notification.Metric;

        var payload = new
        {
            metric.ServerId,
            metric.CpuUsagePercent,
            metric.MemoryUsagePercent,
            metric.DiskUsagePercent,
            metric.ResponseTimeMs,
            Status = metric.Status.ToString(),
            metric.NetworkInMbps,
            metric.NetworkOutMbps,
            metric.CollectedAt
        };

        await _hubContext.Clients.Group($"server-{metric.ServerId}").SendAsync("MetricUpdated", payload, cancellationToken);
        await _hubContext.Clients.All.SendAsync("MetricUpdated", payload, cancellationToken);
    }
}
