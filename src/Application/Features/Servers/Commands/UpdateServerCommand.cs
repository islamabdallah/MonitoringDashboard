using MediatR;

namespace Application.Features.Servers.Commands;

public record UpdateServerCommand(Guid Id, string Name, string Host, int Port, string? Description, string? Environment, string? Tags, bool IsActive) : IRequest;
