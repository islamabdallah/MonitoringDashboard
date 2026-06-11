using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.Queries;

public record GetUsersQuery : IRequest<List<UserDto>>;
