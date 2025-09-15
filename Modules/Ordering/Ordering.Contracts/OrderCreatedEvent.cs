namespace Ordering.Contracts;

public record OrderCreatedEvent(Guid OrderId, string CustomerEmail, decimal TotalAmount, DateTimeOffset CreatedAt);