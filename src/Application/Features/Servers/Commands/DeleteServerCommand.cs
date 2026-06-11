using MediatR;

namespace Application.Features.Servers.Commands;

public record DeleteServerCommand(Guid Id) : IRequest;
