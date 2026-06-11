using Application.Features.Metrics.DTOs;
using MediatR;

namespace Application.Features.Metrics.Queries;

public record GetLatestMetricsQuery(Guid? ServerId = null) : IRequest<IEnumerable<LatestMetricDto>>;
