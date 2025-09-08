using HighThroughputSample.Application.CommandsAndQueries.PageViews.Commands;
using HighThroughputSample.Application.Interfaces;
using HighThroughputSample.Domain.Factories;
using HighThroughputSample.Domain.Repositories;
using HighThroughputSample.Shared.Abstractions.Commands;

namespace HighThroughputSample.Application.CommandsAndQueries.PageViews.Handlers;

public class AddPageViewCommandHandler : ICommandHandler<AddPageViewCommand>
{
    private readonly IPageViewFactory _factory;
    private readonly IMessageBroker _messageBroker;

    public AddPageViewCommandHandler(IPageViewFactory factory, IMessageBroker messageBroker)
    {
        _factory = factory;
        _messageBroker = messageBroker;
    }

    public async Task HandleAsync(AddPageViewCommand command)
    {
        var (id, url) = command;

        var pageView = _factory.Create(id, url);

        await _messageBroker.PublishAsync("page-views", pageView);
    }
}
