using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ServerConfiguration : IEntityTypeConfiguration<Server>
{
    public void Configure(EntityTypeBuilder<Server> builder)
    {
        builder.ToTable("Servers");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Host).IsRequired().HasMaxLength(500);
        builder.Property(s => s.Description).HasMaxLength(1000);
        builder.Property(s => s.Environment).HasMaxLength(100);
        builder.Property(s => s.Tags).HasMaxLength(500);
        builder.Property(s => s.Status).HasConversion<int>();

        builder.HasMany(s => s.Metrics)
            .WithOne(m => m.Server)
            .HasForeignKey(m => m.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.AlertRules)
            .WithOne(ar => ar.Server)
            .HasForeignKey(ar => ar.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Alerts)
            .WithOne(a => a.Server)
            .HasForeignKey(a => a.ServerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Reports)
            .WithOne(r => r.Server)
            .HasForeignKey(r => r.ServerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
