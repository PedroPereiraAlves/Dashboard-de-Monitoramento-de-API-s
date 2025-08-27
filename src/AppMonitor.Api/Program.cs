using AppMonitor.Application.Services;
using AppMonitor.Infrastructure.Data;
using AppMonitor.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using AppMonitor.Application.Interfaces;
using AppMonitor.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Serviços
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddHostedService<EndpointMonitorWorker>();
builder.Services.AddScoped<IEndpointRepository, EndpointRepository>();
builder.Services.AddHostedService<EndpointMonitorWorker>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
