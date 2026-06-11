using Domain.Entities;
using MediatR;

namespace Domain.Events;

public record ReportGeneratedEvent(Report Report) : INotification;
