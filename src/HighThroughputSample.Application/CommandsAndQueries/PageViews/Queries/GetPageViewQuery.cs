using HighThroughputSample.Application.Dtos.PageViews;
using HighThroughputSample.Shared.Abstractions.Queries;

namespace HighThroughputSample.Application.CommandsAndQueries.PageViews.Queries;

public class GetPageViewQuery : IQuery<PageViewDto>
{
    public string Url { get; set; }
}
