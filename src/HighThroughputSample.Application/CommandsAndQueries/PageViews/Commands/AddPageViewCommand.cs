using HighThroughputSample.Shared.Abstractions.Commands;

namespace HighThroughputSample.Application.CommandsAndQueries.PageViews.Commands;

public record AddPageViewCommand(Guid Id, string Url) : ICommand;
