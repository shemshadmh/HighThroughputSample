using HighThroughputSample.Domain.Entities;
using HighThroughputSample.Domain.Repositories;
using HighThroughputSample.Domain.ValueObjects.PageViews;
using HighThroughputSample.Infrastructure.Persistence;
using MongoDB.Driver;

namespace HighThroughputSample.Infrastructure.Repositories;

public class PageViewRepository : IPageViewRepository
{
    private readonly WriteMongoDbContext _writeContext;
    private readonly ReadMongoDbContext _readContext;

    public PageViewRepository(WriteMongoDbContext writeContext, ReadMongoDbContext readContext)
    {
        _writeContext = writeContext;
        _readContext = readContext;
    }

    public async Task AddAsync(PageView pageView)
    {
        var collection = _writeContext.GetCollection<PageView>("PageViews");
        await collection.InsertOneAsync(pageView);
    }

    public async Task<IEnumerable<PageView>> GetAsync(PageViewUrl url)
    {
        var collection = _readContext.GetCollection<PageView>("PageViews");
        var filter = Builders<PageView>.Filter.Eq(e => e.Url, url);
        return await collection.Find(filter).ToListAsync();
    }
}
