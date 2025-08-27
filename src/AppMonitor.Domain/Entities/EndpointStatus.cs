namespace AppMonitor.Domain.Entities;

public class EndpointStatus
{
    public Guid Id { get; set; }
    public Guid EndpointId { get; set; }
    public Endpoint Endpoint { get; set; } = null!;
    public bool IsUp { get; set; }
    public long ResponseTimeMs { get; set; }
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}
