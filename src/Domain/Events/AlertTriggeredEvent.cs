using Domain.Entities;
using MediatR;

namespace Domain.Events;

public record AlertTriggeredEvent(Alert Alert, Server Server) : INotification;
