using HighThroughputSample.Application.CommandsAndQueries.PageViews.Commands;
using HighThroughputSample.Application.CommandsAndQueries.PageViews.Handlers;
using HighThroughputSample.Application.Interfaces;
using HighThroughputSample.Domain.Entities;
using HighThroughputSample.Domain.Factories;
using Moq;

namespace HighThroughputSample.Test.Application;

public class AddPageViewCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidCommand_PublishesToBroker()
    {
        // Arrange (TDD: Test first)
        var mockBroker = new Mock<IMessageBroker>();
        var mockFactory = new Mock<IPageViewFactory>();

        var handler = new AddPageViewCommandHandler(mockFactory.Object, mockBroker.Object);
        var command = new AddPageViewCommand( Id : Guid.NewGuid(), Url : "https://example.com" );

        // Act
        await handler.HandleAsync(command);

        // Assert
        mockBroker.Verify(b => b.PublishAsync(It.IsAny<string>(), It.IsAny<PageView>()), Times.Once);
    }
}
