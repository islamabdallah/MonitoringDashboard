using MediatR;

namespace Application.Features.Alerts.Commands;

public record AcknowledgeAlertCommand(Guid AlertId, Guid UserId) : IRequest;
