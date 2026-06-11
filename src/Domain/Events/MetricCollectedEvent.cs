using Domain.Entities;
using MediatR;

namespace Domain.Events;

public record MetricCollectedEvent(Metric Metric) : INotification;
