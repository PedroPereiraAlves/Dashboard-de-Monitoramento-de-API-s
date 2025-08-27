using AppMonitor.Application.Interfaces;

namespace AppMonitor.Infrastructure.Services;

public class AlertService : IAlertService
{
    public Task SendAlertAsync(string message)
    {
        // Futuro: integrar Discord/Slack/Teams
        Console.WriteLine($"[ALERTA] {message}");
        return Task.CompletedTask;
    }
}
