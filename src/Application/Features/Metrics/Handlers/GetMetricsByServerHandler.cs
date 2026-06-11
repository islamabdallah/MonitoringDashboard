using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.Metrics.DTOs;
using Application.Features.Metrics.Queries;
using Domain.Constants;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Metrics.Handlers;

public class GetMetricsByServerHandler : IRequestHandler<GetMetricsByServerQuery, PaginatedResult<MetricDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMetricsByServerHandler(IApplicationDbContext context) => _context = context;

    public async Task<PaginatedResult<MetricDto>> Handle(
        GetMetricsByServerQuery request, CancellationToken cancellationToken)
    {

        var serverExists = await _context.Servers
            .AnyAsync(s => s.Id == request.ServerId, cancellationToken);

        if (!serverExists)
            throw new NotFoundException("Server", request.ServerId);

        var query = _context.Metrics
            .Where(m => m.ServerId == request.ServerId);

        if (request.From.HasValue)
            query = query.Where(m => m.CollectedAt >= request.From.Value);

        if (request.To.HasValue)
            query = query.Where(m => m.CollectedAt <= request.To.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var ascending = string.Equals(request.SortDirection, SortDirections.Ascending,
                                      StringComparison.OrdinalIgnoreCase);

        query = ascending
            ? query.OrderBy(m => m.CollectedAt)
            : query.OrderByDescending(m => m.CollectedAt);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(m => new MetricDto
            {
                Id                 = m.Id,
                ServerId           = m.ServerId,
                CpuUsagePercent    = m.CpuUsagePercent,
                MemoryUsagePercent = m.MemoryUsagePercent,
                DiskUsagePercent   = m.DiskUsagePercent,
                ResponseTimeMs     = m.ResponseTimeMs,
                Status             = m.Status,
                NetworkInMbps      = m.NetworkInMbps,
                NetworkOutMbps     = m.NetworkOutMbps,
                CollectedAt        = m.CollectedAt,
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<MetricDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
