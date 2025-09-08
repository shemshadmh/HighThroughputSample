using HighThroughputSample.Domain.Entities;
using HighThroughputSample.Domain.Factories;

namespace HighThroughputSample.Test.Domain;

public class PageViewTests
{
    private readonly IPageViewFactory _factory;

    public PageViewTests()
    {
        _factory = new PageViewFactory();
    }

    [Fact]
    public void PageViewAdded_Domain_Event_On_Success()
    {
        var pageView = GetPageView();

        var exception = Record.Exception(() => _factory.Create(Guid.NewGuid(), string.Empty));

        // TODO: Use FluentAssertions
    }

    private PageView GetPageView()
    {
        var pageView = _factory.Create(Guid.NewGuid(), "http://example.com");
        pageView.ClearEvents();
        return pageView;
    }

}
