using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

public class ReportContinuationJob
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReportContinuationJob> _logger;

    public ReportContinuationJob(ApplicationDbContext context, ILogger<ReportContinuationJob> logger)
    {
        _context = context;
        _logger  = logger;
    }

    public async Task ExecuteAsync(Guid reportId)
    {
        _logger.LogInformation("[CONTINUATION] ReportContinuationJob started for Report {ReportId}", reportId);

        var reportData = await _context.Reports
            .Where(r => r.Id == reportId)
            .Select(r => new
            {
                r.Id,
                r.Status,
                r.ServerId,
                ContentLength = r.Content == null ? 0 : r.Content.Length,
                ServerName    = _context.Servers
                                    .Where(s => s.Id == r.ServerId)
                                    .Select(s => s.Name)
                                    .FirstOrDefault() ?? "Unknown"
            })
            .FirstOrDefaultAsync();

        if (reportData == null)
        {
            _logger.LogWarning("[CONTINUATION] Report {ReportId} not found.", reportId);
            return;
        }

        _logger.LogInformation(
            "[CONTINUATION] Post-processing report {ReportId} for server '{ServerName}'. " +
            "Content: {Size} bytes. Status: {Status}",
            reportData.Id,
            reportData.ServerName,
            reportData.ContentLength,
            reportData.Status);

        await Task.Delay(500);

        _logger.LogInformation("[CONTINUATION] ReportContinuationJob completed for Report {ReportId}", reportId);
    }
}
