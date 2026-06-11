using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Server : IAuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string? Description { get; set; }
    public string? Environment { get; set; }
    public string? Tags { get; set; }
    public bool IsActive { get; set; } = true;
    public ServerStatus Status { get; set; } = ServerStatus.Unknown;
    public DateTime? LastCheckedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<Metric> Metrics { get; set; } = new List<Metric>();
    public ICollection<AlertRule> AlertRules { get; set; } = new List<AlertRule>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
