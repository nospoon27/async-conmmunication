namespace Ordering.App.Domain.Entities;

public class Order
{
    private Order()
    {
        
    }
    
    public Guid Id { get; private set; }

    public string CustomerEmail { get; private set; } = null!;

    public decimal TotalAmount { get; private set; }

    public DateTimeOffset CreatedAt { get; private  set; }

    public bool IsCancelled { get; set; }

    public string? CancellationReason { get; set; }

    public static Order Create(string customerEmail, decimal total)
    {
        if (string.IsNullOrEmpty(customerEmail))
            throw new ArgumentException("Customer email is required");
        
        if (total <= 0)
            throw new ArgumentException("Total must be greater than 0");
        
        return new Order
        {
            Id = Guid.NewGuid(),
            CustomerEmail = customerEmail,
            TotalAmount = total,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}