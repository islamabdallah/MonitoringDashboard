using MediatR;

namespace Application.Features.Reports.Queries;

public record DownloadReportQuery(Guid ReportId, Guid RequestingUserId) : IRequest<DownloadReportResult>;

public record DownloadReportResult(byte[] Content, string FileName, string ContentType);
