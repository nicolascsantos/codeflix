using FC.CodeFlix.Catalog.Infra.Messaging.Configuration;
using FluentAssertions;
using Moq;
using RabbitMQ.Client;

namespace FC.CodeFlix.Catalog.UnitTests.Infra.Messaging
{
    public class ChannelManagerTest
    {
        [Fact]
        public async Task GetChannelWaitsForConnectionAndReusesOpenChannel()
        {
            var connectionSource = new TaskCompletionSource<IConnection>();
            var channel = new Mock<IChannel>();
            var connection = new Mock<IConnection>();
            connection.Setup(x => x.CreateChannelAsync(
                    It.IsAny<CreateChannelOptions?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(channel.Object);
            var manager = new ChannelManager(connectionSource.Task);

            var channelTask = manager.GetChannel();
            channelTask.IsCompleted.Should().BeFalse();

            connectionSource.SetResult(connection.Object);

            (await channelTask).Should().BeSameAs(channel.Object);
            (await manager.GetChannel()).Should().BeSameAs(channel.Object);
            connection.Verify(x => x.CreateChannelAsync(
                It.Is<CreateChannelOptions>(options =>
                    options.PublisherConfirmationsEnabled &&
                    options.PublisherConfirmationTrackingEnabled),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
