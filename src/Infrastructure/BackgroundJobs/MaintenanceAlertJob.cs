using Domain.Constants;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

public class MaintenanceAlertJob
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MaintenanceAlertJob> _logger;

    public MaintenanceAlertJob(ApplicationDbContext context, ILogger<MaintenanceAlertJob> logger)
    {
        _context = context;
        _logger  = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("[DELAYED] MaintenanceAlertJob started.");

        var threshold = DateTime.UtcNow.AddHours(-1);

        var degradedServers = await _context.Servers
            .Where(s => s.IsActive &&
                        s.Status == ServerStatus.Degraded &&
                        s.LastCheckedAt < threshold)
            .Select(s => new { s.Id, s.Name, s.Host })
            .ToListAsync();

        if (!degradedServers.Any())
        {
            _logger.LogInformation("No degraded servers found requiring maintenance alerts.");
            return;
        }

        var adminUserIds = await _context.UserRoles
            .Where(ur => _context.Roles
                .Where(r => r.Name == Roles.Admin)
                .Select(r => r.Id)
                .Contains(ur.RoleId))
            .Select(ur => ur.UserId)
            .Distinct()
            .ToListAsync();

        _logger.LogInformation(
            "Found {ServerCount} degraded servers. Notifying {AdminCount} admins.",
            degradedServers.Count, adminUserIds.Count);

        foreach (var server in degradedServers)
        {
            _logger.LogWarning(
                "MAINTENANCE ALERT: Server '{Name}' ({Host}) has been degraded for over 1 hour.",
                server.Name, server.Host);
        }

        _logger.LogInformation("[DELAYED] MaintenanceAlertJob completed.");
    }
}
