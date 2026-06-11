using Application.Features.Auth.Commands;
using Application.Common.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers;

public class RegisterHandler : IRequestHandler<RegisterCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public RegisterHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {

        if (await _context.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
            throw new ValidationException("Email", "An account with this email already exists.");

        if (await _context.Users.AnyAsync(u => u.Username == request.Username, cancellationToken))
            throw new ValidationException("Username", "This username is already taken.");

        var userRoleId = await _context.Roles
            .Where(r => r.Name == Roles.User)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (userRoleId == Guid.Empty)
            throw new DomainException("Default 'User' role not found. Ensure seed data has been applied.");

        var userId = Guid.NewGuid();

        var user = new User
        {
            Id           = userId,
            Username     = request.Username,
            Email        = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow,
            CreatedBy    = "system"
        };

        var roleAssignment = new UserRole
        {
            UserId     = userId,
            RoleId     = userRoleId,
            AssignedAt = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user, cancellationToken);
        await _context.UserRoles.AddAsync(roleAssignment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return userId;
    }
}
