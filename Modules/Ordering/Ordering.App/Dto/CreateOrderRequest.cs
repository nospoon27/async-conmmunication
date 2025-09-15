namespace Ordering.App.Dto;

public record CreateOrderRequest
{
    public string CustomerEmail { get; set; } = null!;
    public decimal TotalAmount { get; set; }
}