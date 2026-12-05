using FC.CodeFlix.Catalog.API.Configurations;
using FC.CodeFlix.Catalog.Application.EventHandlers;
using FC.CodeFlix.Catalog.Application.Interfaces;
using FC.CodeFlix.Catalog.Domain.Events;
using FC.CodeFlix.Catalog.Domain.SeedWork;
using FC.CodeFlix.Catalog.Infra.Messaging.Producer;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using RabbitMQ.Client;

namespace FC.CodeFlix.Catalog.EndToEndTests.Base
{
    public class MessagingConfigurationTest
    {
        [Fact]
        public void ResolvesVideoUploadedHandlerWithoutOpeningRabbitMQConnection()
        {
            var services = new ServiceCollection();
            services.AddUseCases(new ConfigurationBuilder().Build());
            services.Replace(ServiceDescriptor.Singleton(Task.FromResult(new Mock<IConnection>().Object)));

            using var serviceProvider = services.BuildServiceProvider();

            serviceProvider.GetRequiredService<IMessageProducer>()
                .Should().BeOfType<RabbitMQProducer>();
            serviceProvider.GetRequiredService<IDomainEventHandler<VideoUploadedEvent>>()
                .Should().BeOfType<SendToEncoderEventHandler>();
        }
    }
}
