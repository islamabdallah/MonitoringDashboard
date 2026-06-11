using Application.Features.Servers.Commands;
using Application.Common.Interfaces;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Servers.Handlers;

public class DeleteServerHandler : IRequestHandler<DeleteServerCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteServerHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteServerCommand request, CancellationToken cancellationToken)
    {
        var server = await _context.Servers
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Server", request.Id);

        server.IsActive = false;
        server.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
