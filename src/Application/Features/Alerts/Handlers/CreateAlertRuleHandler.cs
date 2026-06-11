using Application.Features.Alerts.Commands;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Alerts.Handlers;

public class CreateAlertRuleHandler : IRequestHandler<CreateAlertRuleCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateAlertRuleHandler(IApplicationDbContext context) => _context = context;

    public async Task<Guid> Handle(CreateAlertRuleCommand request, CancellationToken cancellationToken)
    {
        var serverExists = await _context.Servers.AnyAsync(s => s.Id == request.ServerId, cancellationToken);
        if (!serverExists) throw new NotFoundException("Server", request.ServerId);

        var rule = new AlertRule
        {
            Id = Guid.NewGuid(),
            ServerId = request.ServerId,
            Name = request.Name,
            RuleType = request.RuleType,
            ThresholdValue = request.ThresholdValue,
            Severity = request.Severity,
            CooldownMinutes = request.CooldownMinutes,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _context.AlertRules.AddAsync(rule, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return rule.Id;
    }
}
