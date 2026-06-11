using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IReportGenerator
{
    Task<string> GenerateReportContentAsync(Report report, CancellationToken cancellationToken = default);
}
