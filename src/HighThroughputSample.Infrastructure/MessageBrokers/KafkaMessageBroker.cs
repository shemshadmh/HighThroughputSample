using Confluent.Kafka;
using HighThroughputSample.Application.Interfaces;
using HighThroughputSample.Domain.Entities;
using System.Text.Json;

namespace HighThroughputSample.Infrastructure.MessageBrokers;

public class KafkaMessageBroker : IMessageBroker
{
    private readonly ProducerConfig _config;
    private readonly IProducer<string, string> _producer;

    public KafkaMessageBroker(string bootstrapServers)
    {
        _config = new ProducerConfig { BootstrapServers = bootstrapServers }; // Configure via appsettings
        _producer = new ProducerBuilder<string, string>(_config).Build();
    }

    public async Task PublishAsync(string topic, PageView message)
    {
        var serializedMessage = JsonSerializer.Serialize(message);
        await _producer.ProduceAsync(topic, new Message<string, string> { Key = message.Id.ToString(), Value = serializedMessage });
    }
}
