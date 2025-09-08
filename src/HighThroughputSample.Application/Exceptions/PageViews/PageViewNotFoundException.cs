using HighThroughputSample.Shared.Abstractions.Exceptions;

namespace HighThroughputSample.Application.Exceptions.PageViews;

public class PageViewNotFoundException : PageViewException
{
    public string Url { get; }

    public PageViewNotFoundException(string url) : base($"Page View with URL '{url}' was not found.")
        => Url = url;
}