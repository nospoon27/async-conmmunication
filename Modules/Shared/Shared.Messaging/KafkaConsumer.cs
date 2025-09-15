using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Shared.Messaging;

public class KafkaConsumer<TMessage> : BackgroundService
{
    private readonly IMessageHandler<TMessage> _messageHandler;
    private readonly string _topic;
    private readonly IConsumer<string,TMessage> _consumer;
    
    public KafkaConsumer(
        IOptions<KafkaOptions> kafkaOptions,
        IMessageHandler<TMessage> messageHandler)
    {
        _messageHandler = messageHandler;
        var options = kafkaOptions.Value;
        _topic = options.Topic;

        var config = new ConsumerConfig
        {
            BootstrapServers = options.BootstrapServers,
            GroupId = options.GroupId
        };
        _consumer = new ConsumerBuilder<string,TMessage>(config)
            .SetValueDeserializer(new KafkaJsonDeserializer<TMessage>())
            .Build();
    }
    
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.Run(() => ConsumeAsync(stoppingToken), stoppingToken);
    }

    private async Task ConsumeAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = _consumer.Consume(stoppingToken);
                await _messageHandler.HandleAsync(result.Message.Value, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _consumer.Close();
        return base.StopAsync(cancellationToken);
    }
}