using Domain.Constants;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Helpers;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private static readonly string DbName = $"IntegrationTestDb_{Guid.NewGuid()}";
    private static bool _seeded = false;
    private static readonly object _lock = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(DbName));

            services.AddScoped<Application.Common.Interfaces.IApplicationDbContext>(
                sp => sp.GetRequiredService<ApplicationDbContext>());

            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();

            lock (_lock)
            {
                if (!_seeded)
                {
                    SeedTestData(db);
                    _seeded = true;
                }
            }
        });
    }

    private static void SeedTestData(ApplicationDbContext db)
    {
        if (db.Roles.Any()) return;

        var adminRoleId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var userRoleId  = Guid.Parse("00000000-0000-0000-0000-000000000002");

        db.Roles.AddRange(
            new Domain.Entities.Role { Id = adminRoleId, Name = Roles.Admin, Description = "Administrator" },
            new Domain.Entities.Role { Id = userRoleId,  Name = Roles.User,  Description = "Standard user" }
        );
        db.SaveChanges();

        var adminId = Guid.NewGuid();
        db.Users.Add(new Domain.Entities.User
        {
            Id           = adminId,
            Username     = "testadmin",
            Email        = "admin@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow,
            CreatedBy    = "system"
        });
        db.SaveChanges();

        db.UserRoles.AddRange(
            new Domain.Entities.UserRole { UserId = adminId, RoleId = adminRoleId, AssignedAt = DateTime.UtcNow },
            new Domain.Entities.UserRole { UserId = adminId, RoleId = userRoleId,  AssignedAt = DateTime.UtcNow }
        );
        db.SaveChanges();

        db.Servers.Add(new Domain.Entities.Server
        {
            Id        = Guid.NewGuid(),
            Name      = "Test Server",
            Host      = "192.168.1.1",
            Port      = 80,
            IsActive  = true,
            Status    = Domain.Enums.ServerStatus.Online,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "system"
        });
        db.SaveChanges();
    }
}
