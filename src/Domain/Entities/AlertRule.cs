using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class AlertRule : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ServerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public AlertRuleType RuleType { get; set; }
    public double ThresholdValue { get; set; }
    public AlertSeverity Severity { get; set; }
    public bool IsActive { get; set; } = true;

    public int CooldownMinutes { get; set; } = 5;
    public DateTime? LastTriggeredAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public Server Server { get; set; } = null!;
}
