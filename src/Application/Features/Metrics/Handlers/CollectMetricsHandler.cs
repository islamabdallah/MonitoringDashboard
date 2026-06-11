using Application.Features.Metrics.Commands;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Metrics.Handlers;

public class CollectMetricsHandler : IRequestHandler<CollectMetricsCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IMetricSimulator _simulator;
    private readonly IPublisher _publisher;

    public CollectMetricsHandler(IApplicationDbContext context, IMetricSimulator simulator, IPublisher publisher)
    {
        _context = context;
        _simulator = simulator;
        _publisher = publisher;
    }

    public async Task Handle(CollectMetricsCommand request, CancellationToken cancellationToken)
    {
        var activeServers = await _context.Servers
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var server in activeServers)
        {
            var metric = _simulator.SimulateMetric(server.Id);
            metric.Id = Guid.NewGuid();
            metric.CollectedAt = DateTime.UtcNow;
            metric.CreatedAt = DateTime.UtcNow;

            await _context.Metrics.AddAsync(metric, cancellationToken);

            server.Status = metric.Status;
            server.LastCheckedAt = DateTime.UtcNow;
            server.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await _publisher.Publish(new MetricCollectedEvent(metric), cancellationToken);

            await CheckAlertRulesAsync(server, metric, cancellationToken);
        }
    }

    private async Task CheckAlertRulesAsync(Domain.Entities.Server server, Metric metric, CancellationToken cancellationToken)
    {
        var activeRules = await _context.AlertRules
            .Where(r => r.ServerId == server.Id && r.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var rule in activeRules)
        {

            if (rule.LastTriggeredAt.HasValue &&
                DateTime.UtcNow - rule.LastTriggeredAt.Value < TimeSpan.FromMinutes(rule.CooldownMinutes))
                continue;

            double metricValue = rule.RuleType switch
            {
                AlertRuleType.CpuUsage => metric.CpuUsagePercent,
                AlertRuleType.MemoryUsage => metric.MemoryUsagePercent,
                AlertRuleType.DiskUsage => metric.DiskUsagePercent,
                AlertRuleType.ResponseTime => metric.ResponseTimeMs,
                _ => 0
            };

            if (metricValue > rule.ThresholdValue)
            {
                var alert = new Alert
                {
                    Id = Guid.NewGuid(),
                    ServerId = server.Id,
                    AlertRuleId = rule.Id,
                    Title = $"{rule.Name} threshold breached on {server.Name}",
                    Message = $"{rule.RuleType} value {metricValue:F1} exceeded threshold of {rule.ThresholdValue}",
                    Severity = rule.Severity,
                    MetricValue = metricValue,
                    ThresholdValue = rule.ThresholdValue,
                    TriggeredAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Alerts.AddAsync(alert, cancellationToken);

                rule.LastTriggeredAt = DateTime.UtcNow;
                rule.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync(cancellationToken);

                await _publisher.Publish(new AlertTriggeredEvent(alert, server), cancellationToken);
            }
        }
    }
}
