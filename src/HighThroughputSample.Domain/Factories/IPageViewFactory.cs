using HighThroughputSample.Domain.Entities;
using HighThroughputSample.Domain.ValueObjects.PageViews;

namespace HighThroughputSample.Domain.Factories;

public interface IPageViewFactory
{
    PageView Create(PageViewId id, PageViewUrl url);
}
