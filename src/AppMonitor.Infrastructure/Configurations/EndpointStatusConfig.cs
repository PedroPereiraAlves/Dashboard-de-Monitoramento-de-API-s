using AppMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppMonitor.Infrastructure.Configurations;

public class EndpointStatusConfig : IEntityTypeConfiguration<EndpointStatus>
{
    public void Configure(EntityTypeBuilder<EndpointStatus> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.CheckedAt).IsRequired();
        builder.Property(s => s.IsUp).IsRequired();
        builder.Property(s => s.ResponseTimeMs).IsRequired();
    }
}
