using Domain.Enums;

namespace Application.Features.Metrics.DTOs;

public record LatestMetricDto(
    Guid ServerId,
    string ServerName,
    double CpuUsagePercent,
    double MemoryUsagePercent,
    double DiskUsagePercent,
    double ResponseTimeMs,
    ServerStatus Status,
    DateTime CollectedAt
);
