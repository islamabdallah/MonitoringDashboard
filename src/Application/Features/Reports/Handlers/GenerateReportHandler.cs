using Application.Features.Reports.Commands;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Hangfire;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Reports.Handlers;

public class GenerateReportHandler : IRequestHandler<GenerateReportCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IBackgroundJobClient _backgroundJobClient;

    public GenerateReportHandler(IApplicationDbContext context, IBackgroundJobClient backgroundJobClient)
    {
        _context = context;
        _backgroundJobClient = backgroundJobClient;
    }

    public async Task<Guid> Handle(GenerateReportCommand request, CancellationToken cancellationToken)
    {
        var serverExists = await _context.Servers.AnyAsync(s => s.Id == request.ServerId, cancellationToken);
        if (!serverExists) throw new NotFoundException("Server", request.ServerId);

        var report = new Report
        {
            Id = Guid.NewGuid(),
            ServerId = request.ServerId,
            Title = request.Title,
            FromDate = request.FromDate,
            ToDate = request.ToDate,
            Status = ReportStatus.Pending,
            RequestedByUserId = request.RequestedByUserId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = request.RequestedByUserId.ToString()
        };

        await _context.Reports.AddAsync(report, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var jobId = _backgroundJobClient.Enqueue<IReportGeneratorService>(
            svc => svc.ProcessReportAsync(report.Id, CancellationToken.None));

        report.HangfireJobId = jobId;
        await _context.SaveChangesAsync(cancellationToken);

        return report.Id;
    }
}
