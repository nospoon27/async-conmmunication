namespace Ordering.Contracts;

public record OrderCancelledEvent(Guid OrderId, string CustomerEmail, string? Reason);