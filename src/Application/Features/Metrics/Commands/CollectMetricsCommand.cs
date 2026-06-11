using MediatR;

namespace Application.Features.Metrics.Commands;

public record CollectMetricsCommand : IRequest;
