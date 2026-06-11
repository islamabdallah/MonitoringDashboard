using Domain.Entities;
using Domain.Constants;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence;

public class DataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DataSeeder> _logger;
    private static readonly Random _random = new(42);

    public DataSeeder(ApplicationDbContext context, ILogger<DataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();

            await SeedRolesAsync();
            await SeedUsersAsync();
            await SeedServersAsync();
            await SeedMetricsAsync();
            await SeedAlertsAsync();
            await SeedReportsAsync();

            _logger.LogInformation("✅ Database seeding completed successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ An error occurred while seeding the database.");
            throw;
        }
    }

    private async Task SeedRolesAsync()
    {
        if (await _context.Roles.AnyAsync()) return;

        var roles = new List<Role>
        {
            new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = Roles.Admin, Description = "Full system access — can manage users, servers, and view all data" },
            new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = Roles.User,  Description = "Read-only dashboard access — can view metrics and reports" }
        };

        await _context.Roles.AddRangeAsync(roles);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} roles.", roles.Count);
    }

    private async Task SeedUsersAsync()
    {
        if (await _context.Users.AnyAsync()) return;

        var adminRoleId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var userRoleId  = Guid.Parse("00000000-0000-0000-0000-000000000002");

        var users = new List<User>
        {
            new() { Id = Guid.NewGuid(), Username = "admin",   Email = "admin@monitoring.local",   PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),   IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-30), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Username = "demo",    Email = "demo@monitoring.local",    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo@123"),    IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-20), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Username = "john",    Email = "john@monitoring.local",    PasswordHash = BCrypt.Net.BCrypt.HashPassword("John@123"),    IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-15), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Username = "sarah",   Email = "sarah@monitoring.local",   PasswordHash = BCrypt.Net.BCrypt.HashPassword("Sarah@123"),   IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-10), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Username = "michael", Email = "michael@monitoring.local", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Michael@123"), IsActive = false, CreatedAt = DateTime.UtcNow.AddDays(-5), CreatedBy = "system" },
        };

        await _context.Users.AddRangeAsync(users);
        await _context.SaveChangesAsync();

        var userRoles = new List<UserRole>
        {
            new() { UserId = users[0].Id, RoleId = adminRoleId, AssignedAt = DateTime.UtcNow.AddDays(-30) },
            new() { UserId = users[0].Id, RoleId = userRoleId,  AssignedAt = DateTime.UtcNow.AddDays(-30) },
            new() { UserId = users[1].Id, RoleId = userRoleId,  AssignedAt = DateTime.UtcNow.AddDays(-20) },
            new() { UserId = users[2].Id, RoleId = userRoleId,  AssignedAt = DateTime.UtcNow.AddDays(-15) },
            new() { UserId = users[3].Id, RoleId = userRoleId,  AssignedAt = DateTime.UtcNow.AddDays(-10) },
            new() { UserId = users[4].Id, RoleId = userRoleId,  AssignedAt = DateTime.UtcNow.AddDays(-5)  },
        };

        await _context.UserRoles.AddRangeAsync(userRoles);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} users.", users.Count);
    }

    private async Task SeedServersAsync()
    {
        if (await _context.Servers.AnyAsync()) return;

        var servers = new List<Server>
        {
            new() { Id = Guid.NewGuid(), Name = "Web Server 01",      Host = "192.168.1.10", Port = 80,   Description = "Primary web server — handles all public traffic",    Environment = "Production", Tags = "web,nginx,frontend",       IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Web Server 02",      Host = "192.168.1.14", Port = 80,   Description = "Secondary web server — load balanced with WS01",     Environment = "Production", Tags = "web,nginx,frontend",       IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "API Server 01",      Host = "192.168.1.11", Port = 5000, Description = "Main .NET 10 API backend — primary instance",          Environment = "Production", Tags = "api,dotnet,backend",       IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "API Server 02",      Host = "192.168.1.15", Port = 5000, Description = "Main .NET 10 API backend — secondary instance",        Environment = "Production", Tags = "api,dotnet,backend",       IsActive = true,  Status = ServerStatus.Degraded,    LastCheckedAt = DateTime.UtcNow.AddMinutes(-3),  CreatedAt = DateTime.UtcNow.AddDays(-45), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Database Primary",   Host = "192.168.1.12", Port = 1433, Description = "SQL Server 2022 — primary database node",              Environment = "Production", Tags = "db,sqlserver,primary",     IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Database Replica",   Host = "192.168.1.16", Port = 1433, Description = "SQL Server 2022 — read replica for reporting",         Environment = "Production", Tags = "db,sqlserver,replica",     IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-30), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Cache Server",       Host = "192.168.1.13", Port = 6379, Description = "Redis 7 — distributed cache and SignalR backplane",   Environment = "Production", Tags = "cache,redis,signalr",      IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Message Queue",      Host = "192.168.1.17", Port = 5672, Description = "RabbitMQ — async message broker",                      Environment = "Production", Tags = "queue,rabbitmq,async",     IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-20), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "File Storage",       Host = "192.168.1.18", Port = 9000, Description = "MinIO S3-compatible — file and report storage",        Environment = "Production", Tags = "storage,minio,files",      IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-2),  CreatedAt = DateTime.UtcNow.AddDays(-15), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Monitoring Agent",   Host = "192.168.1.19", Port = 9090, Description = "Prometheus metrics collector agent",                   Environment = "Production", Tags = "monitoring,prometheus",    IsActive = false, Status = ServerStatus.Offline,     LastCheckedAt = DateTime.UtcNow.AddHours(-2),    CreatedAt = DateTime.UtcNow.AddDays(-10), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Staging API",        Host = "192.168.2.11", Port = 5000, Description = "Staging API — pre-production testing environment",     Environment = "Staging",    Tags = "api,staging,testing",     IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-5),  CreatedAt = DateTime.UtcNow.AddDays(-30), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Staging Database",   Host = "192.168.2.12", Port = 1433, Description = "Staging SQL Server — mirrors production schema",       Environment = "Staging",    Tags = "db,sqlserver,staging",    IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-5),  CreatedAt = DateTime.UtcNow.AddDays(-30), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Dev API Server",     Host = "192.168.3.11", Port = 5000, Description = "Development API — for active development and testing", Environment = "Development",Tags = "api,development,dev",     IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-10), CreatedAt = DateTime.UtcNow.AddDays(-20), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Dev Database",       Host = "192.168.3.12", Port = 1433, Description = "Development SQL Server — dev and unit test data",      Environment = "Development",Tags = "db,sqlserver,dev",        IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-10), CreatedAt = DateTime.UtcNow.AddDays(-20), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), Name = "Load Balancer",      Host = "192.168.1.1",  Port = 443,  Description = "HAProxy — routes traffic to web and API servers",      Environment = "Production", Tags = "lb,haproxy,network",       IsActive = true,  Status = ServerStatus.Online,      LastCheckedAt = DateTime.UtcNow.AddMinutes(-1),  CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
        };

        await _context.Servers.AddRangeAsync(servers);
        await _context.SaveChangesAsync();

        var alertRules = servers.SelectMany(s => new List<AlertRule>
        {
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "High CPU",       RuleType = AlertRuleType.CpuUsage,    ThresholdValue = 85,   Severity = AlertSeverity.High,     CooldownMinutes = 5,  IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "Critical CPU",   RuleType = AlertRuleType.CpuUsage,    ThresholdValue = 95,   Severity = AlertSeverity.Critical, CooldownMinutes = 2,  IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "High Memory",    RuleType = AlertRuleType.MemoryUsage, ThresholdValue = 85,   Severity = AlertSeverity.High,     CooldownMinutes = 5,  IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "Critical Memory",RuleType = AlertRuleType.MemoryUsage, ThresholdValue = 95,   Severity = AlertSeverity.Critical, CooldownMinutes = 2,  IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "High Disk",      RuleType = AlertRuleType.DiskUsage,   ThresholdValue = 80,   Severity = AlertSeverity.Medium,   CooldownMinutes = 30, IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "Critical Disk",  RuleType = AlertRuleType.DiskUsage,   ThresholdValue = 90,   Severity = AlertSeverity.Critical, CooldownMinutes = 10, IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "Slow Response",  RuleType = AlertRuleType.ResponseTime,ThresholdValue = 1000, Severity = AlertSeverity.Medium,   CooldownMinutes = 3,  IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
            new() { Id = Guid.NewGuid(), ServerId = s.Id, Name = "Very Slow",      RuleType = AlertRuleType.ResponseTime,ThresholdValue = 3000, Severity = AlertSeverity.High,     CooldownMinutes = 2,  IsActive = true, CreatedAt = DateTime.UtcNow.AddDays(-60), CreatedBy = "system" },
        }).ToList();

        await _context.AlertRules.AddRangeAsync(alertRules);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {ServerCount} servers with {RuleCount} alert rules.", servers.Count, alertRules.Count);
    }

    private async Task SeedMetricsAsync()
    {
        if (await _context.Metrics.AnyAsync()) return;

        var servers = await _context.Servers.ToListAsync();
        var metrics = new List<Metric>();
        var now = DateTime.UtcNow;

        foreach (var server in servers.Where(s => s.IsActive))
        {

            for (int i = 720; i >= 0; i--)
            {
                var collectedAt = now.AddMinutes(-i * 2);
                var metric = GenerateRealisticMetric(server, collectedAt);
                metrics.Add(metric);
            }
        }

        const int batchSize = 500;
        for (int i = 0; i < metrics.Count; i += batchSize)
        {
            var batch = metrics.Skip(i).Take(batchSize).ToList();
            await _context.Metrics.AddRangeAsync(batch);
            await _context.SaveChangesAsync();
        }

        _logger.LogInformation("Seeded {Count} historical metrics across {ServerCount} servers.", metrics.Count, servers.Count(s => s.IsActive));
    }

    private async Task SeedAlertsAsync()
    {
        if (await _context.Alerts.AnyAsync()) return;

        var servers = await _context.Servers.Where(s => s.IsActive).ToListAsync();
        var adminUser = await _context.Users.FirstAsync(u => u.Email == "admin@monitoring.local");
        var alerts = new List<Alert>();
        var now = DateTime.UtcNow;

        var alertData = new[]
        {
            new { Title = "High CPU Usage",       Message = "CPU usage exceeded 85% threshold",        Severity = AlertSeverity.High,     HoursAgo = 1.5,  Acked = true  },
            new { Title = "Critical Memory",      Message = "Memory usage exceeded 95% threshold",     Severity = AlertSeverity.Critical, HoursAgo = 3.0,  Acked = true  },
            new { Title = "Slow Response Time",   Message = "Response time exceeded 1000ms threshold", Severity = AlertSeverity.Medium,   HoursAgo = 5.0,  Acked = true  },
            new { Title = "High Disk Usage",      Message = "Disk usage exceeded 80% threshold",       Severity = AlertSeverity.Medium,   HoursAgo = 8.0,  Acked = true  },
            new { Title = "Critical CPU Spike",   Message = "CPU usage exceeded 95% threshold",        Severity = AlertSeverity.Critical, HoursAgo = 10.0, Acked = true  },
            new { Title = "High CPU Usage",       Message = "CPU usage exceeded 85% threshold",        Severity = AlertSeverity.High,     HoursAgo = 12.0, Acked = false },
            new { Title = "Memory Warning",       Message = "Memory usage exceeded 85% threshold",     Severity = AlertSeverity.High,     HoursAgo = 14.0, Acked = false },
            new { Title = "Very Slow Response",   Message = "Response time exceeded 3000ms threshold", Severity = AlertSeverity.High,     HoursAgo = 16.0, Acked = false },
            new { Title = "Critical Disk Space",  Message = "Disk usage exceeded 90% threshold",       Severity = AlertSeverity.Critical, HoursAgo = 18.0, Acked = false },
            new { Title = "High CPU Usage",       Message = "CPU usage exceeded 85% threshold",        Severity = AlertSeverity.High,     HoursAgo = 20.0, Acked = false },
            new { Title = "Low Memory",           Message = "Memory usage exceeded 85% threshold",     Severity = AlertSeverity.High,     HoursAgo = 22.0, Acked = false },
            new { Title = "Network Degradation",  Message = "Response time exceeded 1000ms threshold", Severity = AlertSeverity.Medium,   HoursAgo = 24.0, Acked = false },
            new { Title = "CPU Overload",         Message = "CPU usage exceeded 95% threshold",        Severity = AlertSeverity.Critical, HoursAgo = 36.0, Acked = true  },
            new { Title = "Disk Near Full",       Message = "Disk usage exceeded 90% threshold",       Severity = AlertSeverity.Critical, HoursAgo = 48.0, Acked = true  },
            new { Title = "Memory Critical",      Message = "Memory usage exceeded 95% threshold",     Severity = AlertSeverity.Critical, HoursAgo = 72.0, Acked = true  },
        };

        int serverIndex = 0;
        foreach (var data in alertData)
        {
            var server = servers[serverIndex % servers.Count];
            serverIndex++;

            var triggeredAt = now.AddHours(-data.HoursAgo);
            alerts.Add(new Alert
            {
                Id = Guid.NewGuid(),
                ServerId = server.Id,
                Title = $"{data.Title} — {server.Name}",
                Message = $"{data.Message} on {server.Name} ({server.Host})",
                Severity = data.Severity,
                MetricValue = data.Severity == AlertSeverity.Critical ? _random.Next(90, 100) : _random.Next(80, 95),
                ThresholdValue = data.Severity == AlertSeverity.Critical ? 95 : 85,
                IsAcknowledged = data.Acked,
                AcknowledgedByUserId = data.Acked ? adminUser.Id : null,
                AcknowledgedAt = data.Acked ? triggeredAt.AddMinutes(_random.Next(5, 60)) : null,
                TriggeredAt = triggeredAt,
                CreatedAt = triggeredAt,
                CreatedBy = "system"
            });
        }

        await _context.Alerts.AddRangeAsync(alerts);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} historical alerts.", alerts.Count);
    }

    private async Task SeedReportsAsync()
    {
        if (await _context.Reports.AnyAsync()) return;

        var servers = await _context.Servers.Where(s => s.IsActive).Take(5).ToListAsync();
        var adminUser = await _context.Users.FirstAsync(u => u.Email == "admin@monitoring.local");
        var demoUser  = await _context.Users.FirstAsync(u => u.Email == "demo@monitoring.local");
        var now = DateTime.UtcNow;

        var reports = new List<Report>
        {
            new()
            {
                Id = Guid.NewGuid(), ServerId = servers[0].Id,
                Title = "Daily Performance Report — Web Server 01",
                FromDate = now.AddDays(-1), ToDate = now,
                Status = ReportStatus.Completed,
                Content = GenerateReportContent(servers[0].Name, now.AddDays(-1), now),
                CompletedAt = now.AddHours(-1),
                RequestedByUserId = adminUser.Id,
                CreatedAt = now.AddHours(-2), CreatedBy = adminUser.Id.ToString()
            },
            new()
            {
                Id = Guid.NewGuid(), ServerId = servers[1].Id,
                Title = "Weekly Summary — API Server 01",
                FromDate = now.AddDays(-7), ToDate = now,
                Status = ReportStatus.Completed,
                Content = GenerateReportContent(servers[1].Name, now.AddDays(-7), now),
                CompletedAt = now.AddHours(-3),
                RequestedByUserId = adminUser.Id,
                CreatedAt = now.AddHours(-4), CreatedBy = adminUser.Id.ToString()
            },
            new()
            {
                Id = Guid.NewGuid(), ServerId = servers[2].Id,
                Title = "Database Health Report — Last 24 Hours",
                FromDate = now.AddDays(-1), ToDate = now,
                Status = ReportStatus.Completed,
                Content = GenerateReportContent(servers[2].Name, now.AddDays(-1), now),
                CompletedAt = now.AddHours(-5),
                RequestedByUserId = demoUser.Id,
                CreatedAt = now.AddHours(-6), CreatedBy = demoUser.Id.ToString()
            },
            new()
            {
                Id = Guid.NewGuid(), ServerId = servers[3].Id,
                Title = "Monthly Report — Cache Server",
                FromDate = now.AddDays(-30), ToDate = now,
                Status = ReportStatus.Processing,
                RequestedByUserId = adminUser.Id,
                CreatedAt = now.AddMinutes(-10), CreatedBy = adminUser.Id.ToString()
            },
            new()
            {
                Id = Guid.NewGuid(), ServerId = servers[4].Id,
                Title = "Incident Analysis Report — Staging API",
                FromDate = now.AddDays(-3), ToDate = now,
                Status = ReportStatus.Pending,
                RequestedByUserId = demoUser.Id,
                CreatedAt = now.AddMinutes(-2), CreatedBy = demoUser.Id.ToString()
            },
            new()
            {
                Id = Guid.NewGuid(), ServerId = servers[0].Id,
                Title = "Performance Report — Web Server 01 (Failed)",
                FromDate = now.AddDays(-14), ToDate = now.AddDays(-7),
                Status = ReportStatus.Failed,
                ErrorMessage = "Timeout while aggregating metrics. Too much data in range.",
                RequestedByUserId = adminUser.Id,
                CreatedAt = now.AddDays(-1), CreatedBy = adminUser.Id.ToString()
            },
        };

        await _context.Reports.AddRangeAsync(reports);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} reports.", reports.Count);
    }

    private Metric GenerateRealisticMetric(Server server, DateTime collectedAt)
    {

        var baseline = server.Name switch
        {
            var n when n.Contains("Database") => (cpu: 35.0, mem: 65.0, disk: 72.0, resp: 45.0),
            var n when n.Contains("Cache")    => (cpu: 15.0, mem: 45.0, disk: 30.0, resp: 5.0),
            var n when n.Contains("API")      => (cpu: 45.0, mem: 55.0, disk: 40.0, resp: 120.0),
            var n when n.Contains("Web")      => (cpu: 40.0, mem: 50.0, disk: 45.0, resp: 80.0),
            var n when n.Contains("Load")     => (cpu: 20.0, mem: 35.0, disk: 25.0, resp: 15.0),
            _                                  => (cpu: 30.0, mem: 50.0, disk: 40.0, resp: 100.0),
        };

        var hour = collectedAt.Hour;
        var businessHourMultiplier = (hour >= 8 && hour <= 18) ? 1.3 : 0.7;

        var isSpiking = _random.Next(0, 20) == 0;
        var spikeMultiplier = isSpiking ? 1.8 : 1.0;

        double cpu  = Math.Min(99, baseline.cpu  * businessHourMultiplier * spikeMultiplier + (_random.NextDouble() * 20 - 10));
        double mem  = Math.Min(99, baseline.mem  * businessHourMultiplier + (_random.NextDouble() * 15 - 5));
        double disk = Math.Min(99, baseline.disk + (_random.NextDouble() * 5));
        double resp = Math.Max(1,  baseline.resp * businessHourMultiplier * spikeMultiplier + (_random.NextDouble() * 100 - 50));

        var status = server.Status == ServerStatus.Offline ? ServerStatus.Offline
            : cpu > 95 || mem > 95 ? ServerStatus.Degraded
            : ServerStatus.Online;

        return new Metric
        {
            Id = Guid.NewGuid(),
            ServerId = server.Id,
            CpuUsagePercent    = Math.Round(Math.Max(1, cpu),  2),
            MemoryUsagePercent = Math.Round(Math.Max(1, mem),  2),
            DiskUsagePercent   = Math.Round(Math.Max(1, disk), 2),
            ResponseTimeMs     = Math.Round(Math.Max(1, resp), 2),
            Status             = status,
            NetworkInMbps      = Math.Round(_random.NextDouble() * 100, 2),
            NetworkOutMbps     = Math.Round(_random.NextDouble() * 50,  2),
            AvailableMemoryMb  = (long)(_random.NextDouble() * 4096 + 512),
            TotalMemoryMb      = 8192,
            CollectedAt        = collectedAt,
            CreatedAt          = collectedAt,
            CreatedBy          = "system"
        };
    }

    private static string GenerateReportContent(string serverName, DateTime from, DateTime to)
    {
        var rand = new Random(serverName.GetHashCode());
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            ServerName = serverName,
            Period = new { From = from, To = to },
            GeneratedAt = DateTime.UtcNow,
            Summary = new
            {
                TotalMetricsCollected = rand.Next(500, 2000),
                TotalAlerts = rand.Next(2, 15),
                AverageCpuUsage = Math.Round(rand.NextDouble() * 40 + 20, 2),
                MaxCpuUsage = Math.Round(rand.NextDouble() * 30 + 65, 2),
                AverageMemoryUsage = Math.Round(rand.NextDouble() * 30 + 40, 2),
                MaxMemoryUsage = Math.Round(rand.NextDouble() * 20 + 75, 2),
                AverageDiskUsage = Math.Round(rand.NextDouble() * 20 + 40, 2),
                AverageResponseTimeMs = Math.Round(rand.NextDouble() * 200 + 50, 2),
                MaxResponseTimeMs = Math.Round(rand.NextDouble() * 1000 + 500, 2),
                UptimePercent = Math.Round(rand.NextDouble() * 5 + 95, 2)
            }
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }
}
