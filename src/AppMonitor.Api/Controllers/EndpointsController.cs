using DomainEndpoint = AppMonitor.Domain.Entities.Endpoint;
using AppMonitor.Domain.Entities;
using AppMonitor.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppMonitor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EndpointsController : ControllerBase
{
    private readonly AppDbContext _db;

    public EndpointsController(AppDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DomainEndpoint endpoint)
    {
        _db.Endpoints.Add(endpoint);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = endpoint.Id }, endpoint);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Endpoints.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var endpoint = await _db.Endpoints.FindAsync(id);
        if (endpoint == null) return NotFound();
        return Ok(endpoint);
    }

    [HttpGet("{id}/status")]
    public async Task<IActionResult> GetStatus(Guid id)
    {
        var statuses = await _db.EndpointStatuses
            .Where(s => s.EndpointId == id)
            .OrderByDescending(s => s.CheckedAt)
            .ToListAsync();

        return Ok(statuses);
    }
}
