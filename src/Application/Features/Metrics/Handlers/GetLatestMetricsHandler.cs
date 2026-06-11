using Application.Features.Metrics.Queries;
using Application.Common.Interfaces;
using Application.Features.Metrics.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Metrics.Handlers;

public class GetLatestMetricsHandler : IRequestHandler<GetLatestMetricsQuery, IEnumerable<LatestMetricDto>>
{
    private readonly IApplicationDbContext _context;

    public GetLatestMetricsHandler(IApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<LatestMetricDto>> Handle(GetLatestMetricsQuery request, CancellationToken cancellationToken)
    {
        var serversQuery = _context.Servers.Where(s => s.IsActive);

        if (request.ServerId.HasValue)
            serversQuery = serversQuery.Where(s => s.Id == request.ServerId.Value);

        var servers = await serversQuery.ToListAsync(cancellationToken);
        var result = new List<LatestMetricDto>();

        foreach (var server in servers)
        {
            var latest = await _context.Metrics
                .Where(m => m.ServerId == server.Id)
                .OrderByDescending(m => m.CollectedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (latest != null)
            {
                result.Add(new LatestMetricDto(
                    server.Id, server.Name,
                    latest.CpuUsagePercent, latest.MemoryUsagePercent,
                    latest.DiskUsagePercent, latest.ResponseTimeMs,
                    latest.Status, latest.CollectedAt));
            }
        }

        return result;
    }
}
