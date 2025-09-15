namespace Ordering.Contracts;

public record IntegrationEvent<T>
{
    public IntegrationEvent(
        string eventType,
        T data)
    {
        EventType = eventType;
        Data = data;
    }
    
    public string EventType { get; set; } = null!;
    public T Data { get; set; }
}