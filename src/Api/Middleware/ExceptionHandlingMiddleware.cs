using Application.Common.Models;
using Domain.Exceptions;
using System.Text.Json;

namespace Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, errors) = exception switch
        {
            ValidationException ve => (StatusCodes.Status400BadRequest, "Validation failed.",
                ve.Errors.SelectMany(e => e.Value.Select(msg => $"{e.Key}: {msg}"))),

            NotFoundException nfe => (StatusCodes.Status404NotFound, nfe.Message,
                Enumerable.Empty<string>()),

            UnauthorizedException ue => (StatusCodes.Status403Forbidden, ue.Message,
                Enumerable.Empty<string>()),

            DomainException de => (StatusCodes.Status400BadRequest, de.Message,
                Enumerable.Empty<string>()),

            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.",
                Enumerable.Empty<string>())
        };

        context.Response.StatusCode = statusCode;

        var response = ApiResponse.Fail(message, errors.Any() ? errors : null);

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
