namespace Ordering.App.Dto;

public class CancelOrderRequest
{
    public Guid Id { get; set; }
    public string? Reason { get; set; }
}