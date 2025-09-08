using HighThroughputSample.Domain.ValueObjects;
using HighThroughputSample.Domain.ValueObjects.PageViews;
using HighThroughputSample.Shared.Abstractions.Domain;

namespace HighThroughputSample.Domain.Entities;

public class PageView : AggregateRoot<PageViewId>
{
    public PageViewId Id { get; private set; }
    public PageViewUrl Url { get; private set; }
    private Timestamp _timestamp;

    internal PageView(PageViewId id, PageViewUrl url)
    {
        Id = id;
        Url = url;
        _timestamp = new Timestamp(DateTime.UtcNow);
    }
}
