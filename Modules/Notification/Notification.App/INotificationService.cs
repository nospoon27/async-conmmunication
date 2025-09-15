namespace Notification.App;

public interface INotificationService
{
    Task SendNotificationAsync(string email, string message);
}