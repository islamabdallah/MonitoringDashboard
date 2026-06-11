namespace Application.Features.Servers.DTOs;

public record CreateServerRequest(
    string Name,
    string Host,
    int Port,
    string? Description,
    string? Environment,
    string? Tags
);
