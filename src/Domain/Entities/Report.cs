using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Report : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ServerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Pending;
    public string? Content { get; set; }
    public string? FilePath { get; set; }
    public string? ErrorMessage { get; set; }
    public string? HangfireJobId { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid RequestedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public Server Server { get; set; } = null!;
}
