using System.Collections.Generic;
using EPiServer;
using EPiServer.Core;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Models;

namespace Ericsson.EmbeddableApplicationSupport
{
    public class TemplateHelper
    {
        /// <summary>
        /// Replaces the resource's content with parameters (used to transform css, js & html to replace variable in the files).
        /// </summary>
        /// <param name="input">The input.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns></returns>
        public static string ReplaceResourceTemplate(string input, Dictionary<string, string> parameters)
        {
            foreach (var keyValuePair in parameters)
            {
                input = input.Replace($"{Constants.Delimiter}{keyValuePair.Key}{Constants.Delimiter}", keyValuePair.Value.ToString());
            }

            return input;
        }

        /// <summary>
        /// Path to dependent resource files (css, js) when the embedded application block is rendered.
        /// </summary>
        /// <param name="resource">The resource.</param>
        /// <param name="blockId">The block identifier.</param>
        /// <returns></returns>
        public static string PathToResource(EmbeddableApplicationManifestDependencyResource resource, int blockId)
        {
            var resourcePath = resource.Path;
            if (resource.IsLocal && resource.ContentId > 0)
            {
                resourcePath = UrlResolver.Current.GetUrl(new ContentReference(resource.ContentId));
                resourcePath = $"/{Constants.EmbeddedResource}/{blockId}{resourcePath}";
            }
            return resourcePath;
        }

        /// <summary>
        /// Gets the asset location for the embedded application block. The asset location points to the content asset folder of that block 
        /// - with the wrapper controller action "EmbeddedResource" to do the text transform (eg: /EmbeddedResource/377591/4a22c6/assets/content/5b153850b9c44fc8accc51695cc219db)
        /// The asset location does not have trailing slash.
        /// </summary>
        /// <param name="blockId">The block identifier.</param>
        /// <returns></returns>
        public static string GetAssetLocation(int blockId)
        {
            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
            var contentAssetHelper = ServiceLocator.Current.GetInstance<ContentAssetHelper>();

            var pathToAssetFolder =
                                UrlResolver.Current.GetUrl(contentAssetHelper.GetAssetFolder(new ContentReference(blockId)).ContentLink,
                                ContentLanguage.PreferredCulture.Name,
                                new VirtualPathArguments() { ContextMode = ContextMode.Default, ValidateTemplate = false });

            var assetUrl = $"/{Constants.EmbeddedResource}/{blockId}{pathToAssetFolder}";
            return assetUrl;
        }
    }
}