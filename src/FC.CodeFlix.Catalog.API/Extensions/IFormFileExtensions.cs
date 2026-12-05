using FC.CodeFlix.Catalog.Application.UseCases.Video.Common;

namespace FC.CodeFlix.Catalog.API.Extensions
{
    public static class IFormFileExtensions
    {
        public static FileInput ToFileInput(this IFormFile? formFile)
        {
            if (formFile is null) return null;

            var fileStream = new MemoryStream();
            formFile.CopyTo(fileStream);
            return new FileInput(Path.GetExtension(formFile.FileName).Replace(".", ""), fileStream, formFile.ContentType);
        }
    }
}
