namespace HighThroughputSample.Shared.Abstractions.Exceptions;

public abstract class PageViewException : Exception
{
    protected PageViewException(string message) : base(message)
    {
    }
}
