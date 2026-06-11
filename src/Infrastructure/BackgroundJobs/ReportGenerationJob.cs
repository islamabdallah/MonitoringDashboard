using Application.Features.Reports.Commands;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

public class ReportGenerationJob
{
    private readonly IReportGeneratorService _reportService;
    private readonly ILogger<ReportGenerationJob> _logger;

    public ReportGenerationJob(IReportGeneratorService reportService, ILogger<ReportGenerationJob> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid reportId)
    {
        _logger.LogInformation("[Hangfire] ReportGenerationJob started for Report {ReportId}", reportId);
        await _reportService.ProcessReportAsync(reportId, CancellationToken.None);
        _logger.LogInformation("[Hangfire] ReportGenerationJob completed for Report {ReportId}", reportId);
    }
}
