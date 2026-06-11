using Application.Features.Servers.DTOs;
using MediatR;

namespace Application.Features.Servers.Queries;

public record GetServerByIdQuery(Guid Id) : IRequest<ServerDetailDto>;
