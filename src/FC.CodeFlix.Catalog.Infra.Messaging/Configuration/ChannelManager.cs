using RabbitMQ.Client;

namespace FC.CodeFlix.Catalog.Infra.Messaging.Configuration
{
    public class ChannelManager
    {
        private readonly Task<IConnection> _connection;
        private IChannel? _channel = null;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public ChannelManager(Task<IConnection> connection)
        {
            _connection = connection;
        }

        public async Task<IChannel> GetChannel()
        {
            await _semaphore.WaitAsync();
            try
            {
                if (_channel is null || _channel.IsClosed)
                {
                    var options = new CreateChannelOptions(
                        publisherConfirmationsEnabled: true,
                        publisherConfirmationTrackingEnabled: true);
                    _channel = await (await _connection).CreateChannelAsync(options);
                }
                return _channel;
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
