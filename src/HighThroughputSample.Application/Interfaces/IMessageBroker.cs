using HighThroughputSample.Domain.Entities;

namespace HighThroughputSample.Application.Interfaces;

public interface IMessageBroker
{
    Task PublishAsync(string topic, PageView message);
}
