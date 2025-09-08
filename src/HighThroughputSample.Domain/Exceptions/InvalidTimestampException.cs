namespace HighThroughputSample.Domain.Exceptions;

public class InvalidTimestampException : Exception
{
    public DateTime Value { get; }

    public InvalidTimestampException(DateTime value) : base($"Value '{value}' is invalid timestamp.")
        => Value = value;
}
