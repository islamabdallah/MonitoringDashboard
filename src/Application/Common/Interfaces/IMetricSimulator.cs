using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IMetricSimulator
{
    Metric SimulateMetric(Guid serverId);
}
