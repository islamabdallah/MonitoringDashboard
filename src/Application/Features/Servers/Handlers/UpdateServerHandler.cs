using Application.Features.Servers.Commands;
using Application.Common.Interfaces;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Servers.Handlers;

public class UpdateServerHandler : IRequestHandler<UpdateServerCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateServerHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(UpdateServerCommand request, CancellationToken cancellationToken)
    {
        var server = await _context.Servers
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Server", request.Id);

        server.Name = request.Name;
        server.Host = request.Host;
        server.Port = request.Port;
        server.Description = request.Description;
        server.Environment = request.Environment;
        server.Tags = request.Tags;
        server.IsActive = request.IsActive;
        server.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
