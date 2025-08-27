using AppMonitor.Application.Interfaces;
using AppMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using AppMonitor.Domain.Entities;

namespace AppMonitor.Infrastructure.Repositories;

public class EndpointRepository : IEndpointRepository
{
    private readonly AppDbContext _db;

    public EndpointRepository(AppDbContext db) => _db = db;

    public Task<List<Endpoint>> GetAllAsync() => _db.Endpoints.ToListAsync();

    public Task AddStatusAsync(EndpointStatus status)
    {
        _db.EndpointStatuses.Add(status);
        return _db.SaveChangesAsync();
    }
}
