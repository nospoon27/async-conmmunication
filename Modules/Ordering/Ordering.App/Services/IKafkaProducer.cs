namespace Ordering.App.Services;

public interface IKafkaProducer
{
    Task PublishAsync<T>(string topic, T message);
}