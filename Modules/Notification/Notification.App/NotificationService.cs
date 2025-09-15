namespace Notification.App;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }
    
    public Task SendNotificationAsync(string email, string message)
    {
        _logger.LogInformation("Sending notification to {Email} with message '{Message}'", email, message);
        return Task.CompletedTask;
    }
}