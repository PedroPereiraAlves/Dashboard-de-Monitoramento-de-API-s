using AppMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppMonitor.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Endpoint> Endpoints => Set<Endpoint>();
    public DbSet<EndpointStatus> EndpointStatuses => Set<EndpointStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new Configurations.EndpointConfig());
        modelBuilder.ApplyConfiguration(new Configurations.EndpointStatusConfig());
    }
}
