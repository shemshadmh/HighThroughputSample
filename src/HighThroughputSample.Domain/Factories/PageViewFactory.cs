using HighThroughputSample.Domain.Entities;
using HighThroughputSample.Domain.ValueObjects;
using HighThroughputSample.Domain.ValueObjects.PageViews;

namespace HighThroughputSample.Domain.Factories;

public sealed class PageViewFactory : IPageViewFactory
{
    public PageView Create(PageViewId id, PageViewUrl url)
    {
        return new PageView(id, url);
    }
}
