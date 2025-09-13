using Confluent.Kafka;
using HighThroughputSample.Domain.Entities;
using HighThroughputSample.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace HighThroughputSample.KafkaConsumer;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Kafka Consumer Started ...");

        // Build the configuration
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())  // Adjust this if the file is elsewhere (see notes below)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // TODO: validate Kafka connection and throw exception if needed

        var config = new ConsumerConfig { GroupId = "event-consumer", BootstrapServers = configuration["Kafka:BootstrapServers"], AutoOffsetReset = AutoOffsetReset.Earliest };
        using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        consumer.Subscribe("page-views");

        // TODO: Validate MongoDB connection and throw exception if needed

        var context = new WriteMongoDbContext(configuration["MongoDB:ConnectionString"], configuration["MongoDB:DatabaseName"]);
        var collection = context.GetCollection<PageView>("PageViews");

        while (true)
        {
            var result = consumer.Consume();
            var pageView = JsonSerializer.Deserialize<PageView>(result.Message.Value);
            await collection.InsertOneAsync(pageView); // Or batch multiple
        }
    }
}
