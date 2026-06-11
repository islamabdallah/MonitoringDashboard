using Application.Features.Servers.Queries;
using Application.Common.Interfaces;
using Application.Features.Servers.DTOs;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Servers.Handlers;

public class GetServerByIdHandler : IRequestHandler<GetServerByIdQuery, ServerDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetServerByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<ServerDetailDto> Handle(GetServerByIdQuery request, CancellationToken cancellationToken)
    {

        var server = await _context.Servers
            .Where(s => s.Id == request.Id)
            .Select(s => new
            {
                s.Id, s.Name, s.Host, s.Port,
                s.Description, s.Environment, s.Tags,
                s.IsActive, s.Status, s.LastCheckedAt, s.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Server", request.Id);

        var latestMetric = await _context.Metrics
            .Where(m => m.ServerId == request.Id)
            .OrderByDescending(m => m.CollectedAt)
            .Select(m => new
            {
                m.CpuUsagePercent,
                m.MemoryUsagePercent,
                m.DiskUsagePercent,
                m.ResponseTimeMs
            })
            .FirstOrDefaultAsync(cancellationToken);

        var totalAlerts = await _context.Alerts
            .CountAsync(a => a.ServerId == request.Id, cancellationToken);

        var unackAlerts = await _context.Alerts
            .CountAsync(a => a.ServerId == request.Id && !a.IsAcknowledged, cancellationToken);

        return new ServerDetailDto(
            server.Id, server.Name, server.Host, server.Port,
            server.Description, server.Environment, server.Tags,
            server.IsActive, server.Status, server.LastCheckedAt, server.CreatedAt,
            latestMetric?.CpuUsagePercent, latestMetric?.MemoryUsagePercent,
            latestMetric?.DiskUsagePercent, latestMetric?.ResponseTimeMs,
            totalAlerts, unackAlerts
        );
    }
}
