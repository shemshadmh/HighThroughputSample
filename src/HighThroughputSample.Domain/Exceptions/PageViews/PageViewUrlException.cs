using HighThroughputSample.Shared.Abstractions.Exceptions;

namespace HighThroughputSample.Domain.Exceptions.PageViews;

public class PageViewUrlException : PageViewException
{
    public PageViewUrlException() : base("Page View URL cannot be empty.")
    {
    }
}
