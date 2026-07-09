using Microsoft.AspNetCore.StaticFiles;

namespace Ericsson.Core.Helpers
{
    public static class MimeTypeHelper
    {
        private static readonly FileExtensionContentTypeProvider Provider = new FileExtensionContentTypeProvider();

        public static string GetMimeTypeForFileExtension(string filePath)
        {
            const string defaultContentType = "application/octet-stream";
            
            if (!Provider.TryGetContentType(filePath, out var contentType))
            {
                contentType = defaultContentType;
            }

            return contentType;
        }
    }
}
