using Domain.Enums;

namespace Application.Features.Alerts.DTOs;

public record AlertRuleDto(
    Guid Id, Guid ServerId, string Name,
    AlertRuleType RuleType, double ThresholdValue,
    AlertSeverity Severity, bool IsActive, int CooldownMinutes,
    DateTime? LastTriggeredAt
);
