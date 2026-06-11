using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("Alerts");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Title).IsRequired().HasMaxLength(300);
        builder.Property(a => a.Message).IsRequired().HasMaxLength(1000);
        builder.Property(a => a.Severity).HasConversion<int>();
        builder.Property(a => a.MetricValue).HasPrecision(10, 2);
        builder.Property(a => a.ThresholdValue).HasPrecision(10, 2);

        builder.HasIndex(a => new { a.ServerId, a.TriggeredAt });
        builder.HasIndex(a => a.IsAcknowledged);

        builder.HasOne(a => a.AlertRule)
            .WithMany()
            .HasForeignKey(a => a.AlertRuleId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
