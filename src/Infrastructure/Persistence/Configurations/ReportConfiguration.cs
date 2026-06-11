using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Title).IsRequired().HasMaxLength(300);
        builder.Property(r => r.Status).HasConversion<int>();
        builder.Property(r => r.Content).HasColumnType("nvarchar(max)");
        builder.Property(r => r.FilePath).HasMaxLength(500);
        builder.Property(r => r.ErrorMessage).HasMaxLength(2000);
        builder.Property(r => r.HangfireJobId).HasMaxLength(100);

        builder.HasIndex(r => new { r.ServerId, r.Status });
        builder.HasIndex(r => r.RequestedByUserId);
    }
}
