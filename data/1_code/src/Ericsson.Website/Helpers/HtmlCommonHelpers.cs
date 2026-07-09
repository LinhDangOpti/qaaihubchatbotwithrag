using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Framework.Web.Resources;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using Ericsson.Core.Services.Interfaces.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace Ericsson.Website.Helpers
{
    /// <summary>
    /// Common HTML helper methods for front-end website. Helper methods with dependencies to the front-end project can be place here if they cannot be placed in Ericsson.Core project.
    /// </summary>
    public static class HtmlCommonHelpers
    {
        /// <summary>
        /// Creates a versioned url for a static asset file (adding a version query string to the asset file).
        /// </summary>
        /// <param name="helper">The HtmlHelper</param>
        /// <param name="rootRelativePath">Root relative path for the asset (ex: ~/static/css/main.css)</param>
        /// <returns></returns>
        public static string VersionResource(this IHtmlHelper helper, string rootRelativePath)
        {
            var memoryCache = ServiceLocator.Current.GetInstance<IMemoryCache>();
            
            // Check if the rootRelativePath is in cache, in that case, return the cached path.
            var cacheKey = $"VersionResource_{rootRelativePath}";

            if (memoryCache.Get(cacheKey) is string cachePath)
                return cachePath;

            // Retrieve current assembly version to build path
            var version = EpiserverApplication.Version;

            var returnValue = $"{rootRelativePath}?v={version}";

            // Set the URL into cache and then return the value
            memoryCache.Set(cacheKey, returnValue);

            return returnValue;
        }

        /// <summary>
        /// Generate body text for mailto link
        /// </summary>
        /// <param name="useKoreanVersion">specific logic for korean</param>
        /// <param name="pageTitle">Title of page</param>
        /// <returns></returns>
        public static string GenerateSharingEmailBody(string pageTitle, bool useKoreanVersion = false)
        {
            if (string.IsNullOrEmpty(pageTitle))
                return string.Empty;

            var resourceKey = useKoreanVersion ? "/socialmediashare/lg_isawthis" : "/socialmediashare/isawthis";
            var body = string.Format(
                Uri.EscapeDataString(LocalizationService.Current.GetString(resourceKey)) +
                "%0D%0A{0}", Uri.EscapeDataString(pageTitle));

            return body;
        }

        /// <summary>
        /// Generate body text for mailto link
        /// </summary>
        /// <param name="url">Link of page</param>
        /// <param name="pageTitle">Title of page</param>
        /// <returns></returns>
        public static string GenerateSharingEmailBody(string url, string pageTitle)
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(pageTitle))
                return string.Empty;

            var body = string.Format(Uri.EscapeDataString(LocalizationService.Current.GetString("/socialmediashare/isawthis")) +
                                     "%0D%0A{0}" +
                                     "%0D%0A{1}",
                                    Uri.EscapeDataString(pageTitle), Uri.EscapeDataString(url));

            return body;
        }

        /// <summary>
        /// Generate Ericsson LG body text for mailto link
        /// </summary>
        /// <param name="url">Link of page</param>
        /// <param name="pageTitle">Title of page</param>
        /// <returns></returns>
        public static string GenerateSharingEmailBodyKorea(string url, string pageTitle)
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(pageTitle))
                return string.Empty;

            var body = string.Format(Uri.EscapeDataString(LocalizationService.Current.GetString("/socialmediashare/lg_isawthis")) +
                                     "%0D%0A{0}" +
                                     "%0D%0A{1}",
                                    Uri.EscapeDataString(pageTitle), Uri.EscapeDataString(url));

            return body;
        }

        /// <summary>
        /// Gets the type of the responsive image (width) base on block's display option.
        /// </summary>
        /// <param name="helper">The helper.</param>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public static string GetResponsiveImageType(this IHtmlHelper helper, ContentData model, int imagePercent = 100)
        {
            // Calculate the unit width (bootstrap) of the responsive image element
            var responsiveImageUnitWidth = helper.GetBlockUnitWidth(model) * imagePercent / 100;

            // Select responsive template base on unit width
            return ResponsiveImageHelpers.GetResponsiveImageTemplateByUnitWidth(responsiveImageUnitWidth);
        }

        public static ClientResourceSettings RequireClientResource(this IHtmlHelper helper, string resourceName, string rawHtml)
        {
            IRequiredClientResourceList clientResourceList = ServiceLocator.Current.GetInstance<IRequiredClientResourceList>();
            return clientResourceList.Require(new ClientResource
            {
                Name = resourceName,
                ResourceType = ClientResourceType.Html,
                InlineContent = rawHtml,
            });
        }

        public static ClientResourceSettings RequireClientResource(this IHtmlHelper helper, ClientResource clientResource)
        {
            var clientResourceList = ServiceLocator.Current.GetInstance<IRequiredClientResourceList>();
            return clientResourceList.Require(clientResource);
        }

        public static ClientResourceSettings RequireLocalization(this IHtmlHelper helper, string name, string translateKey)
        {
            var clientResourceList = ServiceLocator.Current.GetInstance<IRequiredClientResourceList>();
            var localizationService = ServiceLocator.Current.GetInstance<LocalizationService>();
            var value = localizationService.GetString(translateKey);
            var script = $"window.localization = window.localization || {{}};window.localization['{name}'] = `{value}`";
            return clientResourceList.RequireScriptInline(script, "localization", null);
        }


        /// <summary>
        /// Add css file into the html response. Useful when you want to add specific css for a blocks and/or partial views. This method also prevent css duplication when the partial view is included many times in a page. NOTE: For partial views, the css can only be added at footer section for unknown reasons.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="fileName">css file name without extension.</param>
        /// <returns></returns>
        public static ClientResourceSettings RequireCss(this IHtmlHelper helper, string fileName)
        {
            return helper.RequireClientResource(fileName, $"<link rel=\"preload stylesheet\" href=\"{helper.VersionResource($"/static/styles/{fileName}.css")}\" as=\"style\" />");
        }

        /// <summary>
        /// Add js file into the html response. Useful when you want to add specific js for a blocks and/or partial views. This method also prevent css duplication when the partial view is included many times in a page. NOTE: For partial views, the js can only be added at footer section for unknown reasons.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="fileName">js file name without extension.</param>
        /// <param name="dependences">depenendes of js file</param>
        /// <param name="sortIndex">sort index</param>
        /// <returns></returns>
        public static ClientResourceSettings RequireJs(this IHtmlHelper helper, string fileName, List<string> dependences = null, int sortIndex = 0)
        {
            var scriptResource = new ClientResource()
            {
                Name = fileName,
                Dependencies = dependences ?? new List<string>(0),
                ResourceType = ClientResourceType.Script,
                SortIndex = sortIndex,
                Path = helper.GetInternalScriptFilePath(fileName)

            };
            return helper.RequireClientResource(scriptResource);
        }

        /// <summary>
        /// get script path with special filename
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="fileName">js file name without extension.</param>
        /// <returns></returns>
        public static string GetInternalScriptFilePath(this IHtmlHelper helper, string fileName)
        {
            return $"{helper.VersionResource($"/static/js/{fileName}.js")}";
        }


        /// <summary>
        /// Add js file into the html response. Useful when you want to add specific js for a blocks and/or partial views. This method also prevent css duplication when the partial view is included many times in a page. NOTE: For partial views, the js can only be added at footer section for unknown reasons.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="fileName">js file name without extension.</param>
        /// <returns></returns>
        public static ClientResourceSettings RequireJs(this IHtmlHelper helper, string fileName)
        {
            return helper.RequireClientResource(fileName, $"<script type=\"text/javascript\" src=\"{helper.VersionResource($"/static/js/{fileName}.js")}\" />");
        }

        /// <summary>
        /// Add external file into the html response. Useful when you want to add specific js for a blocks and/or partial views.
        /// This method also prevent js duplication when the partial view is included many times in a page. NOTE: For partial views, the js can only be added at footer section for unknown reasons.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="resourceName">The name (identifier string) of the script resource.</param>
        /// <param name="externalPath">External path to script file.</param>
        /// <param name="cookieConsent">Cookie consent requirement (ex: marketing). If specified, the cookie consent must be given for the script to run.</param>
        /// <returns></returns>
        public static ClientResourceSettings RequireExternalJs(this IHtmlHelper helper, string resourceName, string externalPath, string cookieConsent = "")
        {
            var scriptBlock =
                $"<script defer type=\"{(string.IsNullOrWhiteSpace(cookieConsent) ? "text/javascript" : "text/plain")}\" " +
                $"{(string.IsNullOrWhiteSpace(cookieConsent) ? "" : "data-cookieconsent=\"marketing\"")} src=\"{externalPath}\"></script>";

            return helper.RequireClientResource(resourceName, scriptBlock);
        }


        public static string GetAiAttribute(this IHtmlHelper helper, bool isAiGenerated = false)
        {
            if (isAiGenerated)
            {
                return $"data-ai-generated=true";
            }

            return string.Empty;
        }
        
    }
}