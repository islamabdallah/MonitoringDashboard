using Application.Common.Models;
using Application.Features.Servers.DTOs;
using Domain.Constants;
using Domain.Enums;
using MediatR;

namespace Application.Features.Servers.Queries;

public class GetServersQuery : IRequest<PaginatedResult<ServerDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? Environment { get; set; }
    public bool? IsActive { get; set; }
    public ServerStatus? Status { get; set; }
    public string? SortBy { get; set; } = "name";
    public string? SortDirection { get; set; } = SortDirections.Ascending;
}
