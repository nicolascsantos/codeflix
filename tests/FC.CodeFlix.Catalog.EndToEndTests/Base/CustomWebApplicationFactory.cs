using FC.Codeflix.Catalog.Infra.Data.EF;
using FC.CodeFlix.Catalog.Infra.Messaging.Configuration;
using Google.Cloud.Storage.V1;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using RabbitMQ.Client;

namespace FC.CodeFlix.Catalog.EndToEndTests.Base
{
    public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        public Mock<StorageClient> StorageClient { get; private set; }

        public Task<IChannel> RabbitMQChannel => Services.GetRequiredService<ChannelManager>().GetChannel();
        public RabbitMQConfiguration RabbitMQConfiguration => Services.GetRequiredService<IOptions<RabbitMQConfiguration>>().Value;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("EndToEndTest");
            builder.ConfigureServices(services =>
            {
                var descriptor = services.First(s =>
                    s.ServiceType == typeof(StorageClient));
                services.Remove(descriptor);
                services.AddScoped(sp =>
                {
                    StorageClient = new Mock<StorageClient>();
                    return StorageClient.Object;
                });

                var serviceProvider = services.BuildServiceProvider();
                using (var scope = serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetService<CodeflixCatalogDbContext>();
                    ArgumentNullException.ThrowIfNull(context, nameof(context));
                    context.Database.EnsureDeleted();
                    context.Database.EnsureCreated();
                }
            });
            base.ConfigureWebHost(builder);
        }
    }
}
