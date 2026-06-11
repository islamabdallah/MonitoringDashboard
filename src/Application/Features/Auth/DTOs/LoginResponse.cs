namespace Application.Features.Auth.DTOs;

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    string Username,
    string Email,
    IEnumerable<string> Roles
);
