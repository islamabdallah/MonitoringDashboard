using MediatR;

namespace Application.Features.Auth.Commands;

public record RegisterCommand(string Username, string Email, string Password, string ConfirmPassword) : IRequest<Guid>;
