using EPiServer;
using EPiServer.Core;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ericsson.EmbeddableApplicationSupport
{
    /// <summary>
    /// Wrapper controller to perform string replacement on embeddable application block's resources (js, css).
    /// </summary>
    public class EmbeddedResourceController : Controller
    {
        private readonly IContentLoader _contentLoader;

        public EmbeddedResourceController(IContentLoader contentLoader)
        {
            _contentLoader = contentLoader;
        }

        public ActionResult Index(string paths)
        {
            // Try to extract the block Id from path (path is in the format {blockId}/{resource file path}
            var firstSegment = paths.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)[0];
            var resourcePath = paths.Replace(firstSegment, string.Empty);

            if (!string.IsNullOrEmpty(resourcePath))
            {
                // There is a timestamp segment in file's url because of the CDN support module
                var timestamp = resourcePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)[0];
                var actualResourcePath = resourcePath.Replace($"/{timestamp}", string.Empty);

                if (int.TryParse(firstSegment, out var blockId))
                {
                    if (_contentLoader.TryGet<EmbeddableApplicationBlock>(new ContentReference(blockId), out var applicationBlock))
                    {
                        var assetUrl = TemplateHelper.GetAssetLocation(blockId);

                        var resource = UrlResolver.Current.Route(new UrlBuilder(new Uri(actualResourcePath, UriKind.Relative)));
                        if (resource is MediaData mediaData)
                        {
                            // Only transform the text if the extension is in allowed list
                            var extension = Path.GetExtension(paths).ToLower();
                            if (Constants.AllowedExtension.ContainsKey(extension))
                            {
                                // Read string from the file & attepmt to parse it.
                                var streamReader = new StreamReader(mediaData.BinaryData.OpenRead());
                                var fileContent = streamReader.ReadToEnd();

                                // Replace variables in file's content
                                var parameters = new Dictionary<string, string> { { Constants.AssetLocation, assetUrl } };

                                var parsedFileContent =
                                    TemplateHelper.ReplaceResourceTemplate(fileContent, parameters);

                                return File(Encoding.ASCII.GetBytes(parsedFileContent), Constants.AllowedExtension[extension]);
                            }

                            // If the file extension is not in the allowed list, return the actual file.
                            return File(mediaData.BinaryData.OpenRead(), MimeTypeHelper.GetMimeTypeForFileExtension(extension));
                        }
                    }
                }
            }

            return NotFound();
        }
    }
}