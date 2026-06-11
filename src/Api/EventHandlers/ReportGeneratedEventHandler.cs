using Api.Hubs;
using Domain.Events;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace Api.EventHandlers;

public class ReportGeneratedEventHandler : INotificationHandler<ReportGeneratedEvent>
{
    private readonly IHubContext<MonitoringHub> _hubContext;

    public ReportGeneratedEventHandler(IHubContext<MonitoringHub> hubContext) => _hubContext = hubContext;

    public async Task Handle(ReportGeneratedEvent notification, CancellationToken cancellationToken)
    {
        var report = notification.Report;

        var payload = new
        {
            report.Id,
            report.ServerId,
            report.Title,
            Status = report.Status.ToString(),
            report.CompletedAt
        };

        await _hubContext.Clients.All.SendAsync("ReportReady", payload, cancellationToken);
    }
}
