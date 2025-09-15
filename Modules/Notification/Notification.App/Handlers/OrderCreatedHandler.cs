using Ordering.Contracts;
using Shared.Messaging;

namespace Notification.App.Handlers;

public class OrderCreatedHandler(ILogger<OrderCreatedHandler> logger) : IMessageHandler<OrderCreatedEvent>
{
    public Task HandleAsync(OrderCreatedEvent message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation($"Order {message.OrderId} created");
        return Task.CompletedTask;
    }
}