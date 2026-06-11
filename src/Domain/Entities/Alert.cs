using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Alert : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ServerId { get; set; }
    public Guid? AlertRuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public AlertSeverity Severity { get; set; }
    public double MetricValue { get; set; }
    public double ThresholdValue { get; set; }
    public bool IsAcknowledged { get; set; }
    public Guid? AcknowledgedByUserId { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime TriggeredAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public Server Server { get; set; } = null!;
    public AlertRule? AlertRule { get; set; }
}
