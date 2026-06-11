namespace Application.Features.Reports.Commands;

public interface IReportGeneratorService
{
    Task ProcessReportAsync(Guid reportId, CancellationToken cancellationToken);
}
