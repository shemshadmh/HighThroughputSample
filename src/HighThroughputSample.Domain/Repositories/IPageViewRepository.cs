using HighThroughputSample.Domain.Entities;
using HighThroughputSample.Domain.ValueObjects.PageViews;

namespace HighThroughputSample.Domain.Repositories;

public interface IPageViewRepository
{
    Task<IEnumerable<PageView>> GetAsync(PageViewUrl url);
    Task AddAsync(PageView pageView);
}
