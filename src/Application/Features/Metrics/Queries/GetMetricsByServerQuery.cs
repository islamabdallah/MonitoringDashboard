using Application.Common.Models;
using Application.Features.Metrics.DTOs;
using Domain.Constants;
using MediatR;

namespace Application.Features.Metrics.Queries;

public class GetMetricsByServerQuery : IRequest<PaginatedResult<MetricDto>>
{
    public Guid ServerId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? SortDirection { get; set; } = SortDirections.Descending;
}
