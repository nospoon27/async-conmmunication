using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Messaging;

public static class KafkaExtensions
{
    public static void AddProducer<TMessage>(
        this IServiceCollection services, IConfigurationSection configurationSection)
    {
        services.Configure<KafkaOptions>(configurationSection);
        services.AddSingleton<IKafkaProducer<TMessage>, KafkaProducer<TMessage>>();
    }

    public static IServiceCollection AddConsumer<TMessage, THandler>(
        this IServiceCollection services, IConfigurationSection configurationSection)
        where THandler : class, IMessageHandler<TMessage>
    {
        services.Configure<KafkaOptions>(configurationSection);
        services.AddHostedService<KafkaConsumer<TMessage>>();
        services.AddSingleton<IMessageHandler<TMessage>, THandler>();

        return services;
    }
}