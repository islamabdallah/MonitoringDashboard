using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class MetricSimulatorService : IMetricSimulator
{
    private static readonly Random _random = new();

    public Metric SimulateMetric(Guid serverId)
    {

        var isSpiking = _random.Next(0, 10) == 0;
        var isDown = _random.Next(0, 20) == 0;

        var cpu = isDown ? 0 : isSpiking
            ? _random.NextDouble() * 30 + 70
            : _random.NextDouble() * 60 + 10;

        var memory = isDown ? 0 : isSpiking
            ? _random.NextDouble() * 20 + 80
            : _random.NextDouble() * 50 + 30;

        var disk = _random.NextDouble() * 40 + 40;
        var responseTime = isDown ? 0 : isSpiking
            ? _random.NextDouble() * 3000 + 2000
            : _random.NextDouble() * 500 + 50;

        var status = isDown ? ServerStatus.Offline
            : cpu > 90 || memory > 95 ? ServerStatus.Degraded
            : ServerStatus.Online;

        return new Metric
        {
            ServerId = serverId,
            CpuUsagePercent = Math.Round(cpu, 2),
            MemoryUsagePercent = Math.Round(memory, 2),
            DiskUsagePercent = Math.Round(disk, 2),
            ResponseTimeMs = Math.Round(responseTime, 2),
            Status = status,
            NetworkInMbps = Math.Round(_random.NextDouble() * 100, 2),
            NetworkOutMbps = Math.Round(_random.NextDouble() * 50, 2),
            AvailableMemoryMb = (long)(_random.NextDouble() * 4096 + 512),
            TotalMemoryMb = 8192,
            CollectedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
    }
}
