using MediatR;

namespace Application.Features.Servers.Commands;

public record CreateServerCommand(string Name, string Host, int Port, string? Description, string? Environment, string? Tags) : IRequest<Guid>;
