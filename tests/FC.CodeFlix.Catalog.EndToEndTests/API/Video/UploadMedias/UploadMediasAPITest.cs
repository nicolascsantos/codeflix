using FC.CodeFlix.Catalog.Application.Common;
using FC.CodeFlix.Catalog.EndToEndTests.API.Video.Common;
using FC.CodeFlix.Catalog.EndToEndTests.Extensions.Stream;
using FluentAssertions;
using Google.Apis.Upload;
using Google.Cloud.Storage.V1;
using Moq;
using DomainEntities = FC.CodeFlix.Catalog.Domain.Entity;

namespace FC.CodeFlix.Catalog.EndToEndTests.API.Video.UploadMedias
{
    public class UploadMediasAPITest : IDisposable
    {
        private readonly VideoBaseFixture _fixture;

        public UploadMediasAPITest(VideoBaseFixture fixture)
            => _fixture = fixture;

        [Fact(DisplayName = nameof(UploadBanner))]
        [Trait("EndToEnd/API", "Video/UploadMedias - Endpoints")]
        public async Task UploadBanner()
        {
            var exampleVideos = _fixture.GetVideoCollection(5);
            await _fixture.VideoPersistence.InsertList(exampleVideos);

            var videoId = exampleVideos[2].Id;
            var mediaType = "banner";
            var file = _fixture.GetValidImageFileInput();
            var expectedFileName = StorageName.Create(videoId, nameof(DomainEntities.Video.Banner), file.Extension);
            var expectedContent = file.FileStream.ToContentString();

            var (response, output) = await _fixture.APIClient
                .PostFormData<object>($"/api/videos/{videoId}/medias/{mediaType}", file);

            response.Should().NotBeNull();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);
            output.Should().BeNull();

            var videoFromDb = await _fixture.VideoPersistence.GetById(videoId);
            videoFromDb.Should().NotBeNull();
            videoFromDb.Banner!.Path.Should().Be(expectedFileName);

            _fixture.WebAppFactory.StorageClient.Verify(
                x => x.UploadObjectAsync(
                    It.IsAny<string>(),
                    expectedFileName,
                    file.ContentType,
                    It.Is<Stream>(stream => stream.ToContentString() == expectedContent),
                    It.IsAny<UploadObjectOptions>(),
                    It.IsAny<CancellationToken>(),
                    It.IsAny<IProgress<IUploadProgress>>()), Times.Once);
        }

        [Fact(DisplayName = nameof(UploadThumb))]
        [Trait("EndToEnd/API", "Video/UploadMedias - Endpoints")]
        public async Task UploadThumb()
        {
            var exampleVideos = _fixture.GetVideoCollection(5);
            await _fixture.VideoPersistence.InsertList(exampleVideos);

            var videoId = exampleVideos[2].Id;
            var mediaType = "thumbnail";
            var file = _fixture.GetValidImageFileInput();
            var expectedFileName = StorageName.Create(videoId, nameof(DomainEntities.Video.Thumb), file.Extension);
            var expectedContent = file.FileStream.ToContentString();

            var (response, output) = await _fixture.APIClient
                .PostFormData<object>($"/api/videos/{videoId}/medias/{mediaType}", file);

            response.Should().NotBeNull();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);
            output.Should().BeNull();

            var videoFromDb = await _fixture.VideoPersistence.GetById(videoId);
            videoFromDb.Should().NotBeNull();
            videoFromDb.Thumb!.Path.Should().Be(expectedFileName);

            _fixture.WebAppFactory.StorageClient.Verify(
                x => x.UploadObjectAsync(
                    It.IsAny<string>(),
                    expectedFileName,
                    file.ContentType,
                    It.Is<Stream>(stream => stream.ToContentString() == expectedContent),
                    It.IsAny<UploadObjectOptions>(),
                    It.IsAny<CancellationToken>(),
                    It.IsAny<IProgress<IUploadProgress>>()), Times.Once);
        }

        [Fact(DisplayName = nameof(UploadThumbHalf))]
        [Trait("EndToEnd/API", "Video/UploadMedias - Endpoints")]
        public async Task UploadThumbHalf()
        {
            var exampleVideos = _fixture.GetVideoCollection(5);
            await _fixture.VideoPersistence.InsertList(exampleVideos);

            var videoId = exampleVideos[2].Id;
            var mediaType = "thumbnail_half";
            var file = _fixture.GetValidImageFileInput();
            var expectedFileName = StorageName.Create(videoId, nameof(DomainEntities.Video.ThumbHalf), file.Extension);
            var expectedContent = file.FileStream.ToContentString();

            var (response, output) = await _fixture.APIClient
                .PostFormData<object>($"/api/videos/{videoId}/medias/{mediaType}", file);

            response.Should().NotBeNull();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);
            output.Should().BeNull();

            var videoFromDb = await _fixture.VideoPersistence.GetById(videoId);
            videoFromDb.Should().NotBeNull();
            videoFromDb.ThumbHalf!.Path.Should().Be(expectedFileName);

            _fixture.WebAppFactory.StorageClient.Verify(
                x => x.UploadObjectAsync(
                    It.IsAny<string>(),
                    expectedFileName,
                    file.ContentType,
                    It.Is<Stream>(stream => stream.ToContentString() == expectedContent),
                    It.IsAny<UploadObjectOptions>(),
                    It.IsAny<CancellationToken>(),
                    It.IsAny<IProgress<IUploadProgress>>()), Times.Once);
        }


        public void Dispose()
            => _fixture.CleanPersistence();

    }
}
