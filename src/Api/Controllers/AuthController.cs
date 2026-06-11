using Application.Features.Auth.Commands;
using Application.Common.Models;
using Application.Features.Auth.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/v1/auth")]
public class AuthController : BaseController
{

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await Mediator.Send(new LoginCommand(request.Email, request.Password));
        return Ok(ApiResponse<LoginResponse>.Ok(result));
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var userId = await Mediator.Send(new RegisterCommand(
            request.Username, request.Email, request.Password, request.ConfirmPassword));
        return CreatedAtAction(nameof(Login), new { id = userId });
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(RefreshTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
    {
        var result = await Mediator.Send(new RefreshTokenCommand(request.AccessToken, request.RefreshToken));
        return Ok(ApiResponse<RefreshTokenResponse>.Ok(result));
    }
}
