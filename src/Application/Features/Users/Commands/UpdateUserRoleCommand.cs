using MediatR;

namespace Application.Features.Users.Commands;

public record UpdateUserRoleCommand(Guid UserId, string RoleName) : IRequest<Unit>;
