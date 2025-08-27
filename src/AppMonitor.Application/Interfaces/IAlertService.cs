namespace AppMonitor.Application.Interfaces;

public interface IAlertService
{
    Task SendAlertAsync(string message);
}
