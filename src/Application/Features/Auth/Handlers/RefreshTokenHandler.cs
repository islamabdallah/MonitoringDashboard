using Application.Common.Interfaces;
using Application.Features.Auth.Commands;
using Application.Features.Auth.DTOs;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtService           _jwtService;

    public RefreshTokenHandler(IApplicationDbContext context, IJwtService jwtService)
    {
        _context    = context;
        _jwtService = jwtService;
    }

    public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {

        var tokenData = await _context.RefreshTokens
            .Where(rt => rt.Token == request.RefreshToken)
            .Select(rt => new
            {
                rt.Id,
                rt.IsRevoked,
                rt.ExpiresAt,
                rt.UserId,
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (tokenData.IsRevoked)
            throw new UnauthorizedException("Refresh token has been revoked.");

        if (tokenData.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedException("Refresh token has expired.");

        var userData = await _context.Users
            .Where(u => u.Id == tokenData.UserId && u.IsActive)
            .Select(u => new
            {
                u.Id,
                u.Username,
                u.Email,
                u.PasswordHash,
                u.IsActive,
                u.CreatedAt,
                u.CreatedBy,
                u.UpdatedAt,
                u.UpdatedBy
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new UnauthorizedException("User not found or inactive.");

        var roles = await _context.UserRoles
            .Where(ur => ur.UserId == tokenData.UserId)
            .Join(_context.Roles,
                  ur => ur.RoleId,
                  r  => r.Id,
                  (ur, r) => r.Name)
            .ToListAsync(cancellationToken);

        var user = new User
        {
            Id        = userData.Id,
            Username  = userData.Username,
            Email     = userData.Email,
            IsActive  = userData.IsActive,
            CreatedAt = userData.CreatedAt,
            CreatedBy = userData.CreatedBy,
        };

        var oldToken = await _context.RefreshTokens
            .FindAsync(new object[] { tokenData.Id }, cancellationToken);

        if (oldToken != null)
        {
            oldToken.IsRevoked     = true;
            oldToken.RevokedReason = "Replaced by new token";
        }

        var newAccessToken  = _jwtService.GenerateAccessToken(user, roles);
        var newRefreshValue = _jwtService.GenerateRefreshToken();

        var newRefreshToken = new RefreshToken
        {
            Id        = Guid.NewGuid(),
            UserId    = user.Id,
            Token     = newRefreshValue,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        await _context.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new RefreshTokenResponse(newAccessToken, newRefreshValue, DateTime.UtcNow.AddHours(1));
    }
}
