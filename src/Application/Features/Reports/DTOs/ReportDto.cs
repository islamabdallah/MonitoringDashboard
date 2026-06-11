using Domain.Enums;

namespace Application.Features.Reports.DTOs;

public class ReportDto
{
    public Guid Id { get; set; }
    public Guid ServerId { get; set; }
    public string ServerName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public ReportStatus Status { get; set; }
    public string? HangfireJobId { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid RequestedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
}
