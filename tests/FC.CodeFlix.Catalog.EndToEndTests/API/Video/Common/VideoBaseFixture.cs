using FC.CodeFlix.Catalog.API.APIModels.Video;
using FC.CodeFlix.Catalog.Application.UseCases.Video.Common;
using FC.CodeFlix.Catalog.Domain.Enum;
using FC.CodeFlix.Catalog.Domain.Events;
using FC.CodeFlix.Catalog.Domain.SeedWork.SearchableRepository;
using FC.CodeFlix.Catalog.EndToEndTests.API.CastMember.Common;
using FC.CodeFlix.Catalog.EndToEndTests.API.Genre.Common;
using FC.CodeFlix.Catalog.Infra.Messaging.JsonPolicies;
using System.Text;
using System.Text.Json;
using DomainEntity = FC.CodeFlix.Catalog.Domain.Entity;

namespace FC.CodeFlix.Catalog.EndToEndTests.API.Video.Common
{
    [CollectionDefinition(nameof(VideoBaseFixture))]
    public class VideoBaseFixtureCollection : ICollectionFixture<VideoBaseFixture> { }

    public class VideoBaseFixture : GenreBaseFixture
    {
        private const string VIDEO_CREATED_QUEUE = "video.created.queue";
        private const string ROUTING_KEY = "video.created";

        public VideoPersistence VideoPersistence { get; private set; }
        public CastMemberPersistence CastMemberPersistence { get; private set; }

        public VideoBaseFixture() : base()
        {
            VideoPersistence = new VideoPersistence(_dbContext);
            CastMemberPersistence = new CastMemberPersistence(_dbContext);
        }

        #region Video

        public CreateVideoAPIInput GetBasicCreateVideoInput()
            => new CreateVideoAPIInput(
                GetValidTitle(),
                GetValidDescription(),
                GetValidYearLaunched(),
                GetRandomBoolean(),
                GetRandomBoolean(),
                GetValidDuration(),
                GetRandomRating(),
                null,
                null,
                null
                );

        public string GetValidTitle()
            => Faker.Lorem.Letter(100);

        public string GetValidDescription()
           => Faker.Commerce.ProductDescription();

        public int GetValidYearLaunched()
            => Faker.Date.BetweenDateOnly
            (
                new DateOnly(1960, 1, 1),
                new DateOnly(2025, 12, 31)
            ).Year;

        public Rating GetRandomRating()
        {
            var enumValues = Enum.GetValues<Rating>();
            var random = new Random();
            return enumValues[random.Next(enumValues.Length)];
        }

        public DomainEntity.Video GetValidVideoWithAllProperties(string? title = null)
        {
            var video = new DomainEntity.Video(
                title ?? GetValidTitle(),
                GetValidDescription(),
                GetValidYearLaunched(),
                GetRandomBoolean(),
                GetRandomBoolean(),
                GetValidDuration(),
                GetRandomRating()
            );

            video.UpdateBanner(GetValidImagePath());
            video.UpdateThumb(GetValidImagePath());
            video.UpdateThumbHalf(GetValidImagePath());

            video.UpdateMedia(GetValidMediaPath());
            video.UpdateTrailer(GetValidMediaPath());

            return video;
        }

        public IEnumerable<DomainEntity.Video> CloneVideosOrdered(List<DomainEntity.Video> videos, string orderBy, SearchOrder searchOrder)
        {
            var clone = new List<DomainEntity.Video>(videos);
            return (orderBy.ToLower(), searchOrder) switch
            {
                ("title", SearchOrder.Asc) => clone.OrderBy(x => x.Title).ThenBy(x => x.Id),
                ("title", SearchOrder.Desc) => clone.OrderByDescending(x => x.Title).ThenByDescending(x => x.Id),
                ("id", SearchOrder.Asc) => clone.OrderBy(x => x.Id),
                ("id", SearchOrder.Desc) => clone.OrderByDescending(x => x.Id),
                ("createdat", SearchOrder.Asc) => clone.OrderBy(x => x.CreatedAt),
                ("createdat", SearchOrder.Desc) => clone.OrderByDescending(x => x.CreatedAt),
                _ => clone.OrderBy(x => x.Title).ThenBy(x => x.Id)
            };
        }

        public string GetValidImagePath()
       => Faker.Image.PlaceImgUrl();

        public string GetValidMediaPath()
        {
            var exampleMedias = new string[]
            {
            "https://www.googlestorage.com/file-example.mp4",
            "https://www.storage.com/another-example-of-video.mp4",
            "https://www.S3.com.br/example.mp4",
            "https://www.glg.io/file.mp4"
            };
            var random = new Random();
            return exampleMedias[random.Next(exampleMedias.Length)];
        }

        public int GetValidDuration()
            => (new Random()).Next(100, 300);

        public List<DomainEntity.Video> GetVideoCollection(int count = 10)
       => Enumerable
           .Range(1, count)
           .Select(_ =>
           {
               Thread.Sleep(1);
               return GetValidVideoWithAllProperties();
           }).ToList();

        public List<DomainEntity.Video> GetVideoCollection(IEnumerable<string> titles)
           => titles
               .Select(title =>
               {
                   Thread.Sleep(1);
                   return GetValidVideoWithAllProperties(title);
               }).ToList();

        public FileInput GetValidImageFileInput()
        {
            var streamExample = new MemoryStream(Encoding.ASCII.GetBytes("test"));
            var thumbFileInput = new FileInput("jpg", streamExample, "image/jpeg");
            return thumbFileInput;
        }

        public FileInput GetValidMediaFileInput()
        {
            var streamExample = new MemoryStream(Encoding.ASCII.GetBytes("test"));
            var thumbFileInput = new FileInput("mp4", streamExample, "video/mp4");
            return thumbFileInput;
        }


        #endregion

        #region CastMembers

        public List<DomainEntity.CastMember> GetExampleCastMembersList(int length = 10)
            => Enumerable.Range(1, length)
                .Select(_ =>
                {
                    Thread.Sleep(1);
                    return GetExampleCastMember();
                })
                .ToList();

        public DomainEntity.CastMember GetExampleCastMember()
          => new DomainEntity.CastMember(
              GetValidName(),
              GetRandomCastMemberType()
          );

        public CastMemberType GetRandomCastMemberType()
            => (CastMemberType)(new Random().Next(1, 2));

        public string GetValidName()
            => Faker.Name.FullName();

        #endregion

        #region RabbitMQ
        public async Task SetupRabbitMQ()
        {
            var channel = await WebAppFactory.RabbitMQChannel;
            var exchange = WebAppFactory.RabbitMQConfiguration.Exchange
                ?? throw new InvalidOperationException("RabbitMQ exchange is not configured.");
            await channel.ExchangeDeclareAsync(exchange, "direct", durable: true, autoDelete: true);
            await channel.QueueDeclareAsync(VIDEO_CREATED_QUEUE, durable: true, exclusive: false, autoDelete: false);
            await channel.QueueBindAsync(VIDEO_CREATED_QUEUE, exchange, ROUTING_KEY);
            await channel.QueuePurgeAsync(VIDEO_CREATED_QUEUE);
        }

        public async Task TearDownRabbitMQ()
        {
            var channel = await WebAppFactory.RabbitMQChannel;
            var exchange = WebAppFactory.RabbitMQConfiguration.Exchange;
            await channel.QueueUnbindAsync(VIDEO_CREATED_QUEUE, exchange, ROUTING_KEY);
            await channel.QueueDeleteAsync(VIDEO_CREATED_QUEUE, false, false);
            await channel.ExchangeDeleteAsync(exchange, false);
        }

        public async Task<(VideoUploadedEvent?, uint)> ReadMessageFromRabbitMQ()
        {
            var channel = await WebAppFactory.RabbitMQChannel;
            var consumingResult = await channel.BasicGetAsync(VIDEO_CREATED_QUEUE, true)
                ?? throw new InvalidOperationException($"Queue '{VIDEO_CREATED_QUEUE}' is empty.");
            var rawMessage = consumingResult.Body.ToArray();
            var stringMessage = Encoding.UTF8.GetString(rawMessage);
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = new JsonSnakeCasePolicy(),
            };
            var @event = JsonSerializer.Deserialize<VideoUploadedEvent>(stringMessage, jsonOptions)
                ?? throw new InvalidOperationException("RabbitMQ message contains a null video uploaded event.");
            return (@event, consumingResult.MessageCount);
        }
        #endregion

    }
}
