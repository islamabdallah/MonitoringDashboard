using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.Alerts.DTOs;
using Application.Features.Alerts.Queries;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Alerts.Handlers;

public class GetAlertsHandler : IRequestHandler<GetAlertsQuery, PaginatedResult<AlertDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAlertsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResult<AlertDto>> Handle(GetAlertsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Alerts.AsQueryable();

        if (request.ServerId.HasValue)
            query = query.Where(a => a.ServerId == request.ServerId.Value);

        if (request.IsAcknowledged.HasValue)
            query = query.Where(a => a.IsAcknowledged == request.IsAcknowledged.Value);

        if (request.Severity.HasValue)
            query = query.Where(a => a.Severity == request.Severity.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.TriggeredAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new AlertDto
            {
                Id = a.Id,
                ServerId = a.ServerId,
                ServerName = _context.Servers
                                    .Where(s => s.Id == a.ServerId)
                                    .Select(s => s.Name)
                                    .FirstOrDefault() ?? string.Empty,
                Title = a.Title,
                Message = a.Message,
                Severity = a.Severity,
                MetricValue = a.MetricValue,
                ThresholdValue = a.ThresholdValue,
                IsAcknowledged = a.IsAcknowledged,
                AcknowledgedAt = a.AcknowledgedAt,
                TriggeredAt = a.TriggeredAt,
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<AlertDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
