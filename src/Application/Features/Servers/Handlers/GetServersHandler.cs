using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.Servers.DTOs;
using Application.Features.Servers.Queries;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Servers.Handlers;

public class GetServersHandler : IRequestHandler<GetServersQuery, PaginatedResult<ServerDto>>
{
    private readonly IApplicationDbContext _context;

    public GetServersHandler(IApplicationDbContext context) => _context = context;

    public async Task<PaginatedResult<ServerDto>> Handle(GetServersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Servers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(term) ||
                s.Host.ToLower().Contains(term) ||
                (s.Tags != null && s.Tags.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(request.Environment))
            query = query.Where(s => s.Environment == request.Environment);

        if (request.Status.HasValue)
            query = query.Where(s => s.Status == request.Status.Value);

        if (request.IsActive.HasValue)
            query = query.Where(s => s.IsActive == request.IsActive.Value);

        var descending = string.Equals(request.SortDirection, SortDirections.Descending,
                                       StringComparison.OrdinalIgnoreCase);

        query = (request.SortBy?.ToLower()) switch
        {
            "host"      => descending ? query.OrderByDescending(s => s.Host)      : query.OrderBy(s => s.Host),
            "status"    => descending ? query.OrderByDescending(s => s.Status)    : query.OrderBy(s => s.Status),
            "createdat" => descending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt),
            _           => descending ? query.OrderByDescending(s => s.Name)      : query.OrderBy(s => s.Name),
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => new ServerDto
            {
                Id            = s.Id,
                Name          = s.Name,
                Host          = s.Host,
                Port          = s.Port,
                Description   = s.Description,
                Environment   = s.Environment,
                Tags          = s.Tags,
                IsActive      = s.IsActive,
                Status        = s.Status,
                LastCheckedAt = s.LastCheckedAt,
                CreatedAt     = s.CreatedAt,
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<ServerDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
