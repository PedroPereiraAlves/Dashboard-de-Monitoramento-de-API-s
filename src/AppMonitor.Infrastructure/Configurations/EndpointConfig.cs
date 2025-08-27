using AppMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppMonitor.Infrastructure.Configurations;

public class EndpointConfig : IEntityTypeConfiguration<Endpoint>
{
    public void Configure(EntityTypeBuilder<Endpoint> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired();
        builder.Property(e => e.Url).IsRequired();
        builder.HasMany(e => e.StatusHistory)
               .WithOne(s => s.Endpoint)
               .HasForeignKey(s => s.EndpointId);
    }
}
