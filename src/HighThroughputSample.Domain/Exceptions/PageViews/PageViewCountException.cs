using HighThroughputSample.Shared.Abstractions.Exceptions;

namespace HighThroughputSample.Domain.Exceptions.PageViews;

public class PageViewCountException : PageViewException
{
    public PageViewCountException() : base("Page View Count must be a positive integer.")
    {
    }
}
