namespace Application.Features.Auth.DTOs;

public record RefreshTokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);
