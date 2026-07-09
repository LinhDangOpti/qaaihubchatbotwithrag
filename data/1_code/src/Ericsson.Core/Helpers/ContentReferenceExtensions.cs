#nullable enable
using System;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.Linq;
using EPiServer.DataAccess;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.YoutubeData;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Business;
using Ericsson.Core.Exceptions;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;

namespace Ericsson.Core.Helpers
{
    public static class ContentReferenceExtensions
    {
        private static IContentRepository ContentRepository => ServiceLocator.Current.GetInstance<IContentRepository>();
        private static ISettingRepository SettingRepository => ServiceLocator.Current.GetInstance<ISettingRepository>();
        private static IContentLanguageAccessor ContentLanguageAccessor => ServiceLocator.Current.GetInstance<IContentLanguageAccessor>();


        /// <summary>
        /// Fallback to another ContentReference when the original one is null or empty.
        /// </summary>
        /// <param name="contentRef"></param>
        /// <param name="fallback">Fallback value.</param>
        /// <returns></returns>
        public static ContentReference Fallback(this ContentReference contentRef, ContentReference fallback)
        {
            return !ContentReference.IsNullOrEmpty(contentRef) ? contentRef : fallback;
        }

        /// <summary>
        /// Get all blocks by type in current page
        /// </summary>
        /// <param name="currentPage"></param>
        /// <returns></returns>
        public static List<T> GetBlocks<T>(this PublicContentPage currentPage) where T : BlockData
        {
            var properties = currentPage.GetType().GetProperties()
                .Where(i => i.PropertyType.Name == nameof(ContentArea) || i.PropertyType.Name == nameof(XhtmlString))
                .ToList();

            List<T> filteredBlocks = new List<T>();

            foreach (var propertyInfo in properties)
            {
                if (propertyInfo.PropertyType.Name == nameof(ContentArea))
                {
                    var contentArea = (ContentArea)propertyInfo.GetValue(currentPage);

                    if (contentArea is { FilteredItems: not null } && contentArea.FilteredItems.Any())
                    {
                        var blocks = contentArea.FilteredItems
                            .Select(contentRef => ContentRepository.TryGet<IContent>(contentRef.ContentLink, out var content) ? content : null)
                            .OfType<T>()
                            .ToList();

                        if (blocks.Any())
                        {
                            filteredBlocks.AddRange(blocks);
                        }
                    }
                }
                else if (propertyInfo.PropertyType == typeof(XhtmlString))
                {
                    var xhtmlString = (XhtmlString)propertyInfo.GetValue(currentPage);

                    if (xhtmlString == null) continue;

                    foreach (var stringFragment in xhtmlString.Fragments.Where(x => x is ContentFragment))
                    {
                        var fragment = (ContentFragment)stringFragment;
                        if (ContentRepository.TryGet<T>(fragment.ContentLink, out var content))
                        {
                            if (content.GetType().Name.Contains(typeof(T).Name))
                            {
                                filteredBlocks.Add(content);
                            }
                        }
                    }

                }
            }

            return filteredBlocks;
        }

        /// <summary>
        /// Get all blocks from ancestors of provided page.
        /// </summary>
        /// <param name="currentPage"></param>
        /// <typeparam name="T">Type of block which want to get</typeparam>
        /// <returns></returns>
        public static List<T> GetBlocksFromAncestors<T>(this PublicContentPage currentPage) where T : SiteBlockData
        {
            var ancestors = ContentRepository.GetAncestors(currentPage.ContentLink);

            List<T> blockList = new List<T>();

            foreach (var ancestor in ancestors)
            {
                if (ancestor is PublicContentPage publicContentPage)
                {
                    var blocks = publicContentPage.GetBlocks<T>();

                    if(blocks != null && blocks.Any())
                        blockList.AddRange(blocks);
                }
            }

            return blockList;
        }
        
        /// <summary>
        /// Get source (Bright Edge or WordCloud) where related content will be returned from.  
        /// </summary>
        /// <param name="currentPage"></param>
        /// <returns></returns>
        public static RelatedContentSource? GetRelatedContentSource(this PublicContentPage currentPage)
        {
            if (!currentPage.IsEnglishLanguage() ||
                (string.IsNullOrEmpty(SettingRepository.SiteSettings.BrightEdgeRelatedContentAreas) &&
                string.IsNullOrEmpty(SettingRepository.SiteSettings.WordCloudRelatedContentAreas)))
                return null;

            if(!string.IsNullOrEmpty(SettingRepository.SiteSettings.BrightEdgeRelatedContentAreas) &&
               SettingRepository.SiteSettings.BrightEdgeRelatedContentAreas.Contains(currentPage.PageTypeName, StringComparison.OrdinalIgnoreCase))
                return RelatedContentSource.BrightEdge;

            if (!string.IsNullOrEmpty(SettingRepository.SiteSettings.WordCloudRelatedContentAreas) &&
                SettingRepository.SiteSettings.WordCloudRelatedContentAreas.Contains(currentPage.PageTypeName, StringComparison.OrdinalIgnoreCase))
                return RelatedContentSource.WordCloud;

            return null;
        }

        /// <summary>
        /// Return true if current page is a English language version
        /// </summary>
        /// <param name="currentPage"></param>
        /// <returns></returns>
        public static bool IsEnglishLanguage(this PublicContentPage currentPage)
        {
            return currentPage.Language.Name == Global.SiteMasterLanguage;
        }

        public static bool IsNotNullOrEmpty(this ContentReference contentReference)
        {
            return !IsNullOrEmpty(contentReference);
        }
        
        public static bool IsNullOrEmpty(this ContentReference contentReference)
        {
            return ContentReference.IsNullOrEmpty(contentReference);
        }

        public static ContentReference GetOrCreateChildRef<T>(this ContentReference contentReference, string name)
            where T : IContentData
        {
            var foundChildNode = ContentRepository.GetChildren<IContent>(contentReference).FirstOrDefault(_ =>
                _ is T && _.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
            if (foundChildNode !=null)
            {
                return foundChildNode.ContentLink;
            }
            foundChildNode = ContentRepository.GetDefault<T>(contentReference) as IContent;
            foundChildNode!.Name = name;
            return ContentRepository.Save(foundChildNode, SaveAction.Publish, AccessLevel.NoAccess);

        }

        public static T GetOrCreateChildNode<T>(this ContentReference contentReference, string name)
            where T : IContentData
        {
            var foundId = contentReference.GetOrCreateChildRef<T>(name);
            if (ContentRepository.TryGet<T>(foundId, out var content))
            {
                return content;
            }

            throw new NotFoundException($"Can't create child node - {name} for content reference {contentReference}");
        }
        
        public static string GetYoutubeId(this IHasYoutubeMicroData content)
        {
            return content switch
            {
                IYoutubeVideo block => UrlHelpers.GetYoutubeIdFromUrl(block.VideoEntry),
                TeaserEditorialWithVideoBlock teaserBlock => UrlHelpers.GetYoutubeIdFromUrl(teaserBlock.Video),
                VideoPage videoPage => UrlHelpers.GetYoutubeIdFromUrl(videoPage.VideoId),
                _ => string.Empty
            };
        }
        
        public static bool HasMicroDataChanged(this IHasYoutubeMicroData content, VideoResponse response)
        {
            if (!CompareData(content.Title, response.Snippet.Title)) return true;
            if (!CompareData(content.Description, response.Snippet.Description)) return true;
            if (!CompareData(content.Duration, response.ContentDetails.Duration)) return true;
            if (!CompareData(content.UploadDate, response.Snippet.PublishedAt)) return true;
            if (!CompareData(content.ThumbnailUrl, response.Snippet.Thumbnails.Default.Url)) return true;

            return false;

            bool CompareData(string? data1, string? data2)
            {
                return string.Equals(data1 ?? string.Empty, data2 ?? string.Empty, StringComparison.InvariantCultureIgnoreCase);
            }
        }
    }
    
}

