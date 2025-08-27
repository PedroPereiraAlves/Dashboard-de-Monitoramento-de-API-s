using AppMonitor.Application.Interfaces;
using AppMonitor.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;

namespace AppMonitor.Application.Services;

public class EndpointMonitorWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public EndpointMonitorWorker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var httpClient = new HttpClient();

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IEndpointRepository>();

            var endpoints = await repository.GetAllAsync();

            foreach (var endpoint in endpoints)
            {
                var stopwatch = Stopwatch.StartNew();
                bool isUp = true;

                try
                {
                    var response = await httpClient.GetAsync(endpoint.Url, stoppingToken);
                    isUp = response.IsSuccessStatusCode;
                }
                catch
                {
                    isUp = false;
                }

                stopwatch.Stop();

                await repository.AddStatusAsync(new EndpointStatus
                {
                    EndpointId = endpoint.Id,
                    IsUp = isUp,
                    ResponseTimeMs = stopwatch.ElapsedMilliseconds
                });

                if (!isUp)
                {
                    Console.WriteLine($"[ALERTA] {endpoint.Name} está fora do ar!");
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
