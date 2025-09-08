using HighThroughputSample.Shared.Abstractions.Exceptions;

namespace HighThroughputSample.Domain.Exceptions.PageViews;

public class PageViewIdException : PageViewException
{
    public PageViewIdException() : base("Page View ID cannot be empty.")
    {
    }
}
