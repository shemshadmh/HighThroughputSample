using HighThroughputSample.Domain.Exceptions;

namespace HighThroughputSample.Domain.ValueObjects;

public record Timestamp
{
    public DateTime Value { get; }

    public Timestamp(DateTime value)
    {
        // sample validation
        if (value < DateTime.MinValue || value > DateTime.MaxValue)
        {
            throw new InvalidTimestampException(value);
        }

        Value = value;
    }
}
