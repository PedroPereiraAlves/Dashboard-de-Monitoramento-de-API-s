using AppMonitor.Domain.Entities;
namespace AppMonitor.Application.Interfaces;

public interface IEndpointRepository
{
    Task<List<Endpoint>> GetAllAsync();
    Task AddStatusAsync(EndpointStatus status);
}