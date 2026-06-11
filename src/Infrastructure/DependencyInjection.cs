using Application.Common.Interfaces;
using Application.Features.Reports.Commands;
using Domain.Interfaces;
using Hangfire;
using Hangfire.SqlServer;
using Infrastructure.BackgroundJobs;
using Infrastructure.Caching;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string? environment = null)
    {
        var isTesting = environment == "Testing";

        if (!isTesting)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            services.AddScoped<IApplicationDbContext>(provider =>
                provider.GetRequiredService<ApplicationDbContext>());
        }

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<DataSeeder>();

        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrEmpty(redisConnection) && !isTesting)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName  = "MonitoringDashboard:";
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.AddScoped<ICacheService, RedisCacheService>();

        if (!isTesting)
        {
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(
                    configuration.GetConnectionString("DefaultConnection"),
                    new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout     = TimeSpan.FromMinutes(5),
                        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                        QueuePollInterval          = TimeSpan.Zero,
                        UseRecommendedIsolationLevel = true,
                        DisableGlobalLocks         = true
                    }));

            services.AddHangfireServer();
        }

        services.AddScoped<MetricCollectionJob>();
        services.AddScoped<ReportGenerationJob>();
        services.AddScoped<MaintenanceAlertJob>();
        services.AddScoped<ReportContinuationJob>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IMetricSimulator, MetricSimulatorService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IReportGenerator, ReportGeneratorService>();
        services.AddScoped<IReportGeneratorService, ReportGeneratorService>();

        return services;
    }
}
