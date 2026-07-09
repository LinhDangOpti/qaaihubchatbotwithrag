using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Ericsson.Core.Services.Implementations.Caching;

namespace Ericsson.Core.Services.Implementations
{
    public class CfImageResizer : ICdnImageResizer
    {
        private readonly IWebsiteCache _cacheService;
        private readonly IContentLoader _contentLoader;

        public CfImageResizer(IContentLoader contentLoader, ICachingProviderFactory cachingProviderFactory)
        {
            _cacheService = cachingProviderFactory.Create();
            _contentLoader = contentLoader;
        }

        public string ResizeByWidth(string imgLink, int sizeInPixel)
        {
            string resizingSegment = $"/cdn-cgi/image/format=auto,fit=scale-down,width={sizeInPixel}/";
            return BuildImageResizingUrl(imgLink, resizingSegment);
        }

        public string FormatImageUrl(
            ResponsiveImageData imageData,
            int width,
            int aspectWidth,
            int aspectHeight,
            bool keepOriginalAspect,
            bool isHdpi)
        {
            string cacheKey = $"Cf_ResponsiveImage_ImageUrl_Cache_Image:{imageData.Image?.ID}_Width:{width}_AspectWidth:{aspectWidth}_AspectHeight:{aspectHeight}_KeepOriginalAspect:{keepOriginalAspect}_IsHdpi:{isHdpi}";
            if (_cacheService.TryGet(cacheKey, out string resizedImageUrl))
            {
                return resizedImageUrl;
            }

            if (string.IsNullOrEmpty(imageData.Path)) return string.Empty;

            // Use crop coordinate to maintain aspect ratio if original height or width smaller than viewport value.
            // Only trigger this if Image has original width & height value
            if (imageData.OriginalWidth == 0 || imageData.OriginalHeight == 0)
                return imageData.Path;

            var originalRatio = (decimal)imageData.OriginalWidth / imageData.OriginalHeight;
            var viewportRatio = (decimal)aspectWidth / aspectHeight;
            var resizedHeight = (decimal)width * aspectHeight / aspectWidth;

            var resizingSegment = string.Empty;

            // Hdpi image has 2x pixel density.
            var pixelDensity = isHdpi ? 2 : 1;

            // Check aspect ratio vs original ratio
            // If viewport ratio is less than original ratio, we need to resize base on height
            if (originalRatio >= viewportRatio)
            {
                if (imageData.OriginalHeight > pixelDensity * resizedHeight)
                {
                    resizingSegment = $"/cdn-cgi/image/format=auto,fit=scale-down,height={pixelDensity * resizedHeight}/";
                }
            }
            else
            {
                if (imageData.OriginalWidth > pixelDensity * width)
                {
                    resizingSegment = $"/cdn-cgi/image/format=auto,fit=scale-down,width={pixelDensity * width}/";
                }
            }

            if (!keepOriginalAspect)
            {
                if (imageData.OriginalWidth != 0 && imageData.OriginalHeight != 0)
                {
                    var cropCoordinate = imageData.CalculateCroppingCoordinate(width, decimal.ToInt32(resizedHeight), originalRatio, viewportRatio, isHdpi);

                    if (cropCoordinate != null)
                    {
                        // Crop image
                        resizingSegment = $"/cdn-cgi/image/format=auto,fit=crop,width={cropCoordinate.Width},height={cropCoordinate.Height}/";
                    }
                }
            }

            resizedImageUrl = BuildImageResizingUrl(imageData.Path, resizingSegment);

            // Construct cache entry dependency list
            var cacheDependentContents = new List<ContentReference>
            {
                imageData.Image,
            };

            // Add the image's ancestors into cache entry dependency list
            var ancestors = _contentLoader.GetAncestors(imageData.Image);
            cacheDependentContents.AddRange(ancestors.Select(t => t.ContentLink));

            // Make cache entry depend on this image's content reference so when the image is updated, the cache entry will be flushed.
            _cacheService.Insert(cacheKey, resizedImageUrl, _cacheService.GetCacheEvictionPolicy(cacheDependentContents.ToArray()));

            return resizedImageUrl;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="imgLink">Accept both relative url and absolute url.</param>
        /// <param name="resizingSegment">Should starts with '/' and ends with '/'. e.g: /cdn-cgi/image/fit=scale-down,width=375/</param>
        /// <returns></returns>
        private static string BuildImageResizingUrl(string imgLink, string resizingSegment)
        {
            Uri uri = new(imgLink, UriKind.RelativeOrAbsolute);
            if (uri.IsAbsoluteUri)
            {
                UriBuilder uriBuilder = new(uri)
                {
                    Path = resizingSegment + uri.PathAndQuery.TrimStart('/'),
                };

                return uriBuilder.Uri.AbsoluteUri; // AbsoluteUri is always escaped.
            }

            return UriHelper.Encode(new Uri(resizingSegment.Fallback("/") + imgLink.TrimStart('/'), UriKind.Relative));
        }

        public Uri GetOriginalUri(ICdnUri imageUri)
        {
            if (imageUri.IsResizedImage())
            {
                UriBuilder builder = new(imageUri.Uri);
                builder.Path = Regex.Replace(imageUri.Uri.PathAndQuery, "cdn-cgi\\/image\\/[^\\/]+\\/", string.Empty);
                return builder.Uri;
            }

            return imageUri.Uri;
        }
    }
}