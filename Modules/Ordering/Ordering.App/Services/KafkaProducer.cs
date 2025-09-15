using System.Text.Json;
using Confluent.Kafka;

namespace Ordering.App.Services;

public class KafkaProducer : IKafkaProducer, IDisposable
{
    private readonly ILogger<KafkaProducer> _logger;
    private readonly IProducer<string, string> _producer;
    
    public KafkaProducer(
        IConfiguration configuration,
        ILogger<KafkaProducer> logger)
    {
        _logger = logger;
        var bootstrapServices = Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP_SERVERS");
        var config = new ProducerConfig { BootstrapServers = bootstrapServices };
        _producer = new ProducerBuilder<string, string>(config)
            .SetKeySerializer(Serializers.Utf8)
            .SetValueSerializer(Serializers.Utf8)
            .Build();
    }
    
    public async Task PublishAsync<T>(string topic, T message)
    {
        var json = JsonSerializer.Serialize(message);
        var messageToSend = new Message<string, string>
        {
            Key = Guid.NewGuid().ToString(),
            Value = json
        };

        try
        {
            var deliveryResult = await _producer.ProduceAsync(topic, messageToSend);
            _logger.LogInformation("[x] Sent to {Topic}: {Json}", topic, json);
        }
        catch (ProduceException<string, string> e)
        {
            _logger.LogError(e, "[x] Delivery failed: {Reason}", e.Error.Reason);
        }
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}