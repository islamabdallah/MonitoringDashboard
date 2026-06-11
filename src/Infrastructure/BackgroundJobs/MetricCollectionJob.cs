using Application.Features.Metrics.Commands;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

public class MetricCollectionJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<MetricCollectionJob> _logger;

    public MetricCollectionJob(IMediator mediator, ILogger<MetricCollectionJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("[Hangfire] MetricCollectionJob started at {Time}", DateTime.UtcNow);

        try
        {
            await _mediator.Send(new CollectMetricsCommand());
            _logger.LogInformation("[Hangfire] MetricCollectionJob completed at {Time}", DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Hangfire] MetricCollectionJob failed.");
            throw;
        }
    }
}
