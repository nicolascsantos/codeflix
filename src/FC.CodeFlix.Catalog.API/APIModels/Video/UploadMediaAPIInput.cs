using FC.CodeFlix.Catalog.API.Extensions;
using FC.CodeFlix.Catalog.Application.UseCases.Video.UploadMedias;
using FC.CodeFlix.Catalog.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace FC.CodeFlix.Catalog.API.APIModels.Video
{
    public class UploadMediaAPIInput
    {
        private static class MediaType
        {
            public const string Banner = "banner";
            public const string Thumb = "thumbnail";
            public const string ThumbHalf = "thumbnail_half";
            public const string Video = "video";
            public const string Trailer = "trailer";
        }


        [FromForm(Name = "media_file")]
        public IFormFile Media { get; set; }

        public UploadMediasInput ToUploadMediasInput(Guid id, string type)
            => type?.ToLower() switch
            {
                MediaType.Banner => new UploadMediasInput(id, BannerFile: Media.ToFileInput()),
                MediaType.Thumb => new UploadMediasInput(id, ThumbFile: Media.ToFileInput()),
                MediaType.ThumbHalf => new UploadMediasInput(id, ThumbHalfFile: Media.ToFileInput()),
                MediaType.Video => new UploadMediasInput(id, VideoFile: Media.ToFileInput()),
                MediaType.Trailer => new UploadMediasInput(id, TrailerFile: Media.ToFileInput()),
                _ => throw new EntityValidationException($"'{type}' is not a valid media type.")
            };
    }
}
