using Domain.Enums;

namespace Application.Features.Servers.DTOs;

public class ServerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string? Description { get; set; }
    public string? Environment { get; set; }
    public string? Tags { get; set; }
    public bool IsActive { get; set; }
    public ServerStatus Status { get; set; }
    public DateTime? LastCheckedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
