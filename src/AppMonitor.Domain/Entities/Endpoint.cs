namespace AppMonitor.Domain.Entities;

public class Endpoint
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public int CheckIntervalSeconds { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<EndpointStatus> StatusHistory { get; set; } = new List<EndpointStatus>();
}
