using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AlertRuleConfiguration : IEntityTypeConfiguration<AlertRule>
{
    public void Configure(EntityTypeBuilder<AlertRule> builder)
    {
        builder.ToTable("AlertRules");
        builder.HasKey(ar => ar.Id);
        builder.Property(ar => ar.Name).IsRequired().HasMaxLength(200);
        builder.Property(ar => ar.RuleType).HasConversion<int>();
        builder.Property(ar => ar.Severity).HasConversion<int>();
        builder.Property(ar => ar.ThresholdValue).HasPrecision(10, 2);
    }
}
