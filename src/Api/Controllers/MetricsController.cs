using Application.Common.Models;
using Application.Features.Metrics.DTOs;
using Application.Features.Metrics.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/metrics")]
public class MetricsController : BaseController
{

    [HttpGet("server/{serverId:guid}")]
    [ProducesResponseType(typeof(PaginatedResult<MetricDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByServer([FromRoute] Guid serverId, [FromQuery] GetMetricsByServerQuery query)
    {
        query.ServerId = serverId;
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PaginatedResult<MetricDto>>.Ok(result));
    }

    [HttpGet("latest")]
    [ProducesResponseType(typeof(IEnumerable<LatestMetricDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatest([FromQuery] Guid? serverId = null)
    {
        var result = await Mediator.Send(new GetLatestMetricsQuery(serverId));
        return Ok(ApiResponse<IEnumerable<LatestMetricDto>>.Ok(result));
    }
}
