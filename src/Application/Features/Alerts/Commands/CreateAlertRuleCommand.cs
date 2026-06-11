using Domain.Enums;
using MediatR;

namespace Application.Features.Alerts.Commands;

public record CreateAlertRuleCommand(Guid ServerId, string Name, AlertRuleType RuleType, double ThresholdValue, AlertSeverity Severity, int CooldownMinutes) : IRequest<Guid>;
