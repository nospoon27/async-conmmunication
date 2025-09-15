using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace Shared.Messaging;

public class KafkaProducer<TMessage> : IKafkaProducer<TMessage>
{
    private readonly IProducer<string, TMessage> _producer;
    private readonly string _topic;
    
    public KafkaProducer(
        IOptions<KafkaOptions> kafkaProducerOptions)
    {
        var options = kafkaProducerOptions.Value;
        var config = new ProducerConfig
        {
            BootstrapServers = options.BootstrapServers,
        };

        _producer = new ProducerBuilder<string, TMessage>(config)
            .SetValueSerializer(new KafkaJsonSerializer<TMessage>())
            .Build();
        _topic = options.Topic;
    }
    
    public async Task ProduceAsync(TMessage message, CancellationToken cancellationToken = default)
    {
        await _producer.ProduceAsync(_topic, new Message<string, TMessage>
        {
            Value = message,
            Key = "uniq-key"
        }, cancellationToken);
    }

    public void Dispose()
    {
        _producer?.Dispose();
    }
}