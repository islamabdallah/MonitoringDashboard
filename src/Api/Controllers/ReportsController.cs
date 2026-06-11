using Application.Common.Models;
using Application.Features.Reports.Commands;
using Application.Features.Reports.DTOs;
using Application.Features.Reports.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/reports")]
public class ReportsController : BaseController
{

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<ReportDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetReportsQuery query)
    {
        query.RequestedByUserId = CurrentUserId;
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PaginatedResult<ReportDto>>.Ok(result));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Generate([FromBody] GenerateReportRequest request)
    {
        var reportId = await Mediator.Send(new GenerateReportCommand(
            request.ServerId, request.Title, request.FromDate, request.ToDate, CurrentUserId));

        return AcceptedAtAction(nameof(GetAll), new { id = reportId }, new { reportId, message = "Report generation started." });
    }

    [HttpGet("{id:guid}/download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Download([FromRoute] Guid id)
    {
        var result = await Mediator.Send(new DownloadReportQuery(id, CurrentUserId));
        return File(result.Content, result.ContentType, result.FileName);
    }
}
