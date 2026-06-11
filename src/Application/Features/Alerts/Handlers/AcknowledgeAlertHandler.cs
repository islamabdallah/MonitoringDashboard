using Application.Features.Alerts.Commands;
using Application.Common.Interfaces;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Alerts.Handlers;

public class AcknowledgeAlertHandler : IRequestHandler<AcknowledgeAlertCommand>
{
    private readonly IApplicationDbContext _context;

    public AcknowledgeAlertHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(AcknowledgeAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _context.Alerts
            .FirstOrDefaultAsync(a => a.Id == request.AlertId, cancellationToken)
            ?? throw new NotFoundException("Alert", request.AlertId);

        if (alert.IsAcknowledged)
            throw new DomainException("Alert has already been acknowledged.");

        alert.IsAcknowledged = true;
        alert.AcknowledgedByUserId = request.UserId;
        alert.AcknowledgedAt = DateTime.UtcNow;
        alert.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
