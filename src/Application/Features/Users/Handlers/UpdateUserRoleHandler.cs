using Application.Common.Interfaces;
using Application.Features.Users.Commands;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class UpdateUserRoleHandler : IRequestHandler<UpdateUserRoleCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserRoleHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {

        var userExists = await _context.Users
            .AnyAsync(u => u.Id == request.UserId, cancellationToken);

        if (!userExists)
            throw new NotFoundException(nameof(Domain.Entities.User), request.UserId);

        var roleId = await _context.Roles
            .Where(r => r.Name == request.RoleName)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (roleId == Guid.Empty)
            throw new NotFoundException("Role", request.RoleName);

        var alreadyAssigned = await _context.UserRoles
            .AnyAsync(ur => ur.UserId == request.UserId && ur.RoleId == roleId, cancellationToken);

        if (alreadyAssigned)
            throw new DomainException($"User already has the '{request.RoleName}' role.");

        var userRole = new UserRole
        {
            UserId     = request.UserId,
            RoleId     = roleId,
            AssignedAt = DateTime.UtcNow
        };

        await _context.UserRoles.AddAsync(userRole, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
