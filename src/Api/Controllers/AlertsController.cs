using Application.Common.Models;
using Application.Features.Alerts.Commands;
using Application.Features.Alerts.DTOs;
using Application.Features.Alerts.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/alerts")]
public class AlertsController : BaseController
{

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<AlertDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAlerts([FromQuery] GetAlertsQuery query)
    {
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PaginatedResult<AlertDto>>.Ok(result));
    }

    [HttpPost("rules")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRule([FromBody] CreateAlertRuleRequest request)
    {
        var id = await Mediator.Send(new CreateAlertRuleCommand(
            request.ServerId, request.Name, request.RuleType,
            request.ThresholdValue, request.Severity, request.CooldownMinutes));
        return CreatedAtAction(nameof(GetAlerts), new { id }, new { id });
    }

    [HttpPatch("{id:guid}/acknowledge")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Acknowledge([FromRoute] Guid id)
    {
        await Mediator.Send(new AcknowledgeAlertCommand(id, CurrentUserId));
        return NoContent();
    }
}
