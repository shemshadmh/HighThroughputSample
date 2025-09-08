using HighThroughputSample.Application.CommandsAndQueries.PageViews.Queries;
using HighThroughputSample.Application.Dtos.PageViews;
using HighThroughputSample.Application.Exceptions.PageViews;
using HighThroughputSample.Domain.Repositories;
using HighThroughputSample.Shared.Abstractions.Queries;

namespace HighThroughputSample.Application.CommandsAndQueries.PageViews.Handlers;

public sealed class GetPageViewQueryHandler : IQueryHandler<GetPageViewQuery, PageViewDto>
{
    private readonly IPageViewRepository _repository;

    public GetPageViewQueryHandler(IPageViewRepository repository)
    {
        _repository = repository;
    }

    public async Task<PageViewDto> HandleAsync(GetPageViewQuery query)
    {
        var pageViews = await _repository.GetAsync(query.Url);

        if (pageViews is null || !pageViews.Any())
        {
            throw new PageViewNotFoundException(query.Url);
        }

        var returnModel = new PageViewDto(pageViews.First().Id, pageViews.Count());

        return returnModel;
    }
}
