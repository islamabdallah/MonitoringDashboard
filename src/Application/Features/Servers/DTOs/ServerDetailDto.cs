using Domain.Enums;

namespace Application.Features.Servers.DTOs;

public record ServerDetailDto(
    Guid Id,
    string Name,
    string Host,
    int Port,
    string? Description,
    string? Environment,
    string? Tags,
    bool IsActive,
    ServerStatus Status,
    DateTime? LastCheckedAt,
    DateTime CreatedAt,
    double? LatestCpuUsage,
    double? LatestMemoryUsage,
    double? LatestDiskUsage,
    double? LatestResponseTime,
    int TotalAlerts,
    int UnacknowledgedAlerts
);
