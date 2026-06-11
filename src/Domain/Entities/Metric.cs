using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Metric : IAuditableEntity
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
    public long? AvailableMemoryMb { get; set; }
    public long? TotalMemoryMb { get; set; }

    public DateTime CollectedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public Server Server { get; set; } = null!;
}
