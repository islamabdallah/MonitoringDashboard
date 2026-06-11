using Application.Common.Models;
using Application.Features.Reports.DTOs;
using Domain.Enums;
using MediatR;

namespace Application.Features.Reports.Queries;

public class GetReportsQuery : IRequest<PaginatedResult<ReportDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public Guid? ServerId { get; set; }
    public ReportStatus? Status { get; set; }
    public Guid? RequestedByUserId { get; set; }
    public string? SortDirection { get; set; } = "desc";
}
