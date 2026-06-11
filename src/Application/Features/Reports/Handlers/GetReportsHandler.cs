using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.Reports.DTOs;
using Application.Features.Reports.Queries;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Reports.Handlers;

public class GetReportsHandler : IRequestHandler<GetReportsQuery, PaginatedResult<ReportDto>>
{
    private readonly IApplicationDbContext _context;

    public GetReportsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResult<ReportDto>> Handle(GetReportsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Reports.AsQueryable();

        if (request.ServerId.HasValue)
            query = query.Where(r => r.ServerId == request.ServerId.Value);

        if (request.Status.HasValue)
            query = query.Where(r => r.Status == request.Status.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = request.SortDirection == SortDirections.Ascending
            ? query.OrderBy(r => r.CreatedAt)
            : query.OrderByDescending(r => r.CreatedAt);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => new ReportDto
            {
                Id                  = r.Id,
                ServerId            = r.ServerId,
                ServerName          = _context.Servers
                                        .Where(s => s.Id == r.ServerId)
                                        .Select(s => s.Name)
                                        .FirstOrDefault() ?? string.Empty,
                Title               = r.Title,
                FromDate            = r.FromDate,
                ToDate              = r.ToDate,
                Status              = r.Status,
                HangfireJobId       = r.HangfireJobId,
                ErrorMessage        = r.ErrorMessage,
                CompletedAt         = r.CompletedAt,
                RequestedByUserId   = r.RequestedByUserId,
                CreatedAt           = r.CreatedAt,
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<ReportDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
