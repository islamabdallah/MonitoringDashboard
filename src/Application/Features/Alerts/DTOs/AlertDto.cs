using Domain.Enums;

namespace Application.Features.Alerts.DTOs;

public class AlertDto
{
    public Guid Id { get; set; }
    public Guid ServerId { get; set; }
    public string ServerName { get; set; } = string.Empty;
    public Guid? AlertRuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public AlertSeverity Severity { get; set; }
    public double MetricValue { get; set; }
    public double ThresholdValue { get; set; }
    public bool IsAcknowledged { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime TriggeredAt  { get; set; }
}
