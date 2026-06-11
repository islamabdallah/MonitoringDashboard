namespace Application.Features.Servers.DTOs;

public record UpdateServerRequest(
    string Name,
    string Host,
    int Port,
    string? Description,
    string? Environment,
    string? Tags,
    bool IsActive
);
