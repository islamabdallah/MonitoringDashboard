using Application.Common.Interfaces;
using Application.Features.Reports.Commands;
using Domain.Entities;
using Domain.Enums;
using Domain.Events;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.Services;

public class ReportGeneratorService : IReportGenerator, IReportGeneratorService
{
    private readonly ApplicationDbContext _context;
    private readonly IPublisher _publisher;
    private readonly IEmailService _emailService;
    private readonly ILogger<ReportGeneratorService> _logger;

    public ReportGeneratorService(
        ApplicationDbContext context,
        IPublisher publisher,
        IEmailService emailService,
        ILogger<ReportGeneratorService> logger)
    {
        _context = context;
        _publisher = publisher;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task ProcessReportAsync(Guid reportId, CancellationToken cancellationToken)
    {
        var report = await _context.Reports
                        .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken);

        if (report == null)
        {
            _logger.LogWarning("Report {ReportId} not found for processing.", reportId);
            return;
        }

        try
        {
            _logger.LogInformation("Starting report generation for Report {ReportId}", reportId);

            report.Status = ReportStatus.Processing;
            await _context.SaveChangesAsync(cancellationToken);

            await Task.Delay(2000, cancellationToken);

            report.Content = await GenerateReportContentAsync(report, cancellationToken);
            report.Status = ReportStatus.Completed;
            report.CompletedAt = DateTime.UtcNow;
            report.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Report {ReportId} generated successfully.", reportId);

            await _publisher.Publish(new ReportGeneratedEvent(report), cancellationToken);

            var user = await _context.Users.FindAsync(new object[] { report.RequestedByUserId }, cancellationToken);
            if (user != null)
                await _emailService.SendReportReadyEmailAsync(user.Email, user.Username, report.Title, report.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate report {ReportId}", reportId);
            report.Status = ReportStatus.Failed;
            report.ErrorMessage = ex.Message;
            report.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
            throw;
        }
    }

    public async Task<string> GenerateReportContentAsync(Report report, CancellationToken cancellationToken = default)
    {
        var metrics = await _context.Metrics
            .Where(m => m.ServerId == report.ServerId &&
                        m.CollectedAt >= report.FromDate &&
                        m.CollectedAt <= report.ToDate)
            .OrderBy(m => m.CollectedAt)
            .ToListAsync(cancellationToken);

        var alertsCount = await _context.Alerts
            .CountAsync(a => a.ServerId == report.ServerId &&
                             a.TriggeredAt >= report.FromDate &&
                             a.TriggeredAt <= report.ToDate, cancellationToken);

        var reportData = new
        {
            ReportId = report.Id,
            ServerName = report.Server?.Name ?? "Unknown",
            Period = new { From = report.FromDate, To = report.ToDate },
            GeneratedAt = DateTime.UtcNow,
            Summary = new
            {
                TotalMetricsCollected = metrics.Count,
                TotalAlerts = alertsCount,
                AverageCpuUsage = metrics.Any() ? Math.Round(metrics.Average(m => m.CpuUsagePercent), 2) : 0,
                MaxCpuUsage = metrics.Any() ? Math.Round(metrics.Max(m => m.CpuUsagePercent), 2) : 0,
                AverageMemoryUsage = metrics.Any() ? Math.Round(metrics.Average(m => m.MemoryUsagePercent), 2) : 0,
                MaxMemoryUsage = metrics.Any() ? Math.Round(metrics.Max(m => m.MemoryUsagePercent), 2) : 0,
                AverageDiskUsage = metrics.Any() ? Math.Round(metrics.Average(m => m.DiskUsagePercent), 2) : 0,
                AverageResponseTimeMs = metrics.Any() ? Math.Round(metrics.Average(m => m.ResponseTimeMs), 2) : 0,
                MaxResponseTimeMs = metrics.Any() ? Math.Round(metrics.Max(m => m.ResponseTimeMs), 2) : 0,
                UptimePercent = metrics.Any()
                    ? Math.Round(metrics.Count(m => m.Status == ServerStatus.Online) * 100.0 / metrics.Count, 2)
                    : 0
            },
            DataPoints = metrics.Select(m => new
            {
                m.CollectedAt,
                m.CpuUsagePercent,
                m.MemoryUsagePercent,
                m.DiskUsagePercent,
                m.ResponseTimeMs,
                Status = m.Status.ToString()
            }).ToList()
        };

        return JsonSerializer.Serialize(reportData, new JsonSerializerOptions { WriteIndented = true });
    }
}
