using Application.Common.Interfaces;
using Application.Features.Users.DTOs;
using Application.Features.Users.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class GetUsersHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {

        return await _context.Users
            .Select(u => new UserDto
            {
                Id        = u.Id,
                Username  = u.Username,
                Email     = u.Email,
                IsActive  = u.IsActive,
                CreatedAt = u.CreatedAt,
                Roles     = _context.UserRoles
                    .Where(ur => ur.UserId == u.Id)
                    .Join(_context.Roles,
                          ur => ur.RoleId,
                          r  => r.Id,
                          (ur, r) => r.Name)
                    .ToList()
            })
            .OrderBy(u => u.Username)
            .ToListAsync(cancellationToken);
    }
}
