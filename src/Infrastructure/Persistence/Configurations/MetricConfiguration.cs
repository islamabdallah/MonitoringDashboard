using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MetricConfiguration : IEntityTypeConfiguration<Metric>
{
    public void Configure(EntityTypeBuilder<Metric> builder)
    {
        builder.ToTable("Metrics");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.CpuUsagePercent).HasPrecision(5, 2);
        builder.Property(m => m.MemoryUsagePercent).HasPrecision(5, 2);
        builder.Property(m => m.DiskUsagePercent).HasPrecision(5, 2);
        builder.Property(m => m.ResponseTimeMs).HasPrecision(10, 2);
        builder.Property(m => m.Status).HasConversion<int>();

        builder.HasIndex(m => new { m.ServerId, m.CollectedAt });
        builder.HasIndex(m => m.CollectedAt);
    }
}
