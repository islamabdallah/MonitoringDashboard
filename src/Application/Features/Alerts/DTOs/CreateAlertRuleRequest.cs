using Domain.Enums;

namespace Application.Features.Alerts.DTOs;

public record CreateAlertRuleRequest(
    Guid ServerId, string Name,
    AlertRuleType RuleType, double ThresholdValue,
    AlertSeverity Severity, int CooldownMinutes = 5
);
