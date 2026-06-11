using Application.Features.Servers.Commands;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Servers.Handlers;

public class CreateServerHandler : IRequestHandler<CreateServerCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateServerHandler(IApplicationDbContext context) => _context = context;

    public async Task<Guid> Handle(CreateServerCommand request, CancellationToken cancellationToken)
    {
        var server = new Server
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Host = request.Host,
            Port = request.Port,
            Description = request.Description,
            Environment = request.Environment,
            Tags = request.Tags,
            IsActive = true,
            Status = Domain.Enums.ServerStatus.Unknown,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "system"
        };

        await _context.Servers.AddAsync(server, cancellationToken);

        var defaultRules = new List<AlertRule>
        {
            new() { Id = Guid.NewGuid(), ServerId = server.Id, Name = "High CPU", RuleType = AlertRuleType.CpuUsage, ThresholdValue = 85, Severity = AlertSeverity.High, CreatedAt = DateTime.UtcNow, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = server.Id, Name = "High Memory", RuleType = AlertRuleType.MemoryUsage, ThresholdValue = 90, Severity = AlertSeverity.High, CreatedAt = DateTime.UtcNow, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = server.Id, Name = "High Disk", RuleType = AlertRuleType.DiskUsage, ThresholdValue = 90, Severity = AlertSeverity.Critical, CreatedAt = DateTime.UtcNow, CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = server.Id, Name = "Slow Response", RuleType = AlertRuleType.ResponseTime, ThresholdValue = 2000, Severity = AlertSeverity.Medium, CreatedAt = DateTime.UtcNow, CreatedBy = "system" }
        };

        await _context.AlertRules.AddRangeAsync(defaultRules, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return server.Id;
    }
}
