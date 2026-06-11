using Application.Common.Models;
using Application.Features.Servers.Commands;
using Application.Features.Servers.DTOs;
using Application.Features.Servers.Queries;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/servers")]
public class ServersController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetServersQuery query)
    {
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PaginatedResult<ServerDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetServerByIdQuery(id));
        return Ok(ApiResponse<ServerDetailDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create([FromBody] CreateServerRequest request)
    {
        var id = await Mediator.Send(new CreateServerCommand(
            request.Name, request.Host, request.Port,
            request.Description, request.Environment, request.Tags));
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServerRequest request)
    {
        await Mediator.Send(new UpdateServerCommand(
            id, request.Name, request.Host, request.Port,
            request.Description, request.Environment, request.Tags, request.IsActive));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteServerCommand(id));
        return NoContent();
    }
}
