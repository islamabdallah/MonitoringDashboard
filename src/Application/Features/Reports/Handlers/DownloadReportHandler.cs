using Application.Features.Reports.Queries;
using Application.Common.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Application.Features.Reports.Handlers;

public class DownloadReportHandler : IRequestHandler<DownloadReportQuery, DownloadReportResult>
{
    private readonly IApplicationDbContext _context;

    public DownloadReportHandler(IApplicationDbContext context) => _context = context;

    public async Task<DownloadReportResult> Handle(DownloadReportQuery request, CancellationToken cancellationToken)
    {
        var report = await _context.Reports
            .FirstOrDefaultAsync(r => r.Id == request.ReportId, cancellationToken)
            ?? throw new NotFoundException("Report", request.ReportId);

        if (report.Status != ReportStatus.Completed)
            throw new DomainException($"Report is not ready for download. Current status: {report.Status}");

        var content = report.Content ?? "No report content available.";
        var bytes = Encoding.UTF8.GetBytes(content);
        var fileName = $"report_{report.Id}_{report.FromDate:yyyyMMdd}_{report.ToDate:yyyyMMdd}.json";

        return new DownloadReportResult(bytes, fileName, "application/json");
    }
}
