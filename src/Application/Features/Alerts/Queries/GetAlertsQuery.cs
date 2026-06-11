using Application.Common.Models;
using Application.Features.Alerts.DTOs;
using Domain.Enums;
using MediatR;

namespace Application.Features.Alerts.Queries;

public class GetAlertsQuery : IRequest<PaginatedResult<AlertDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? ServerId { get; set; }
    public AlertSeverity? Severity { get; set; }
    public bool? IsAcknowledged { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
