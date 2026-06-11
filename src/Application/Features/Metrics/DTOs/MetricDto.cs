using Domain.Enums;

namespace Application.Features.Metrics.DTOs;

public class MetricDto
{
    public Guid Id { get; set; }
    public Guid ServerId { get; set; }
    public double CpuUsagePercent { get; set; }
    public double MemoryUsagePercent { get; set; }
    public double DiskUsagePercent { get; set; }
    public double ResponseTimeMs { get; set; }
    public ServerStatus Status { get; set; }
    public double? NetworkInMbps { get; set; }
    public double? NetworkOutMbps { get; set; }
    public DateTime CollectedAt { get; set; }
}
