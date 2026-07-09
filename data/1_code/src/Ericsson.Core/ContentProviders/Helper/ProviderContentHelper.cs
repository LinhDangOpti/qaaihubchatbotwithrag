using EPiServer.Core;
using EPiServer.Find.Cms;
using EPiServer.Logging;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.ContentProviders.Provider;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Ericsson.Core.ContentProviders.Helper
{
    /// <summary>
    /// Provider content helper
    /// </summary>
    public static class ProviderContentHelper
    {
        /// <summary>
        /// get all descendants contents of a root by split to multiple parts
        /// </summary>
        /// <param name="contentReference">root content to get descendants</param>
        /// <param name="batch">number of items each request to database</param>
        /// <returns></returns>
        public static IList<IContent> GetDescendantByBatch(ContentReference contentReference, int batch = 50)
        {
            var result = new List<IContent>();
            try
            {
                var descendantsLink = ProviderHelper.ContentRepository.GetDescendents(contentReference).ToList();
                var totalDescendants = descendantsLink.Count;
                var offset = 0;
                while (offset < totalDescendants)
                {
                    var chunkLinks = descendantsLink.Skip(offset).Take(batch);
                    var chunkItems =
                        ProviderHelper.ContentRepository.GetItems(chunkLinks,
                            CultureInfo.InvariantCulture);
                    result.AddRange(chunkItems);
                    offset += batch;
                }

                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return new List<IContent>(0);
            }
        }

        public static bool ContentBelongToAnyProvider(ContentReference contentReference)
        {
            if (!ProviderHelper.ContentRepository.TryGet<IContent>(contentReference, out var content))
            {
                return false;
            }

            return ContentBelongToAnyProvider(content);
        }

        public static bool ContentBelongToAnyProvider(IContent content)
        {
            if (content is not PageData pageData)
            {
                return false;
            }
            if (!ContentIsUnderGlobal(pageData))
            {
                return false;
            }
            var providers = ProviderSettingHelper.GetAllNewsProviders();
            return providers.Any(provider =>
                ContentUnderOriginalFolderOfProvider(provider, pageData) &&
                provider.ContentProviderService.IsValidate(content));
        }

        /// <summary>
        /// Check if reference is descendant's content link of original Folder which current provider mapped to
        /// </summary>
        /// <param name="newsProvider">current provider</param>
        /// <param name="contentReference">contentReference need to check</param>
        /// <param name="referenceInProvider">content reference of current provider if original content is under mapped folder</param>
        /// <returns></returns>
        public static bool ContentUnderOriginalFolderOfProvider(this NewsContentProvider newsProvider,
            ContentReference contentReference, out ContentReference referenceInProvider)
        {
            if (!ProviderHelper.ContentRepository.TryGet<PageData>(contentReference, CultureInfo.InvariantCulture,
                    out var content))
            {
                referenceInProvider = default;
                return false;
            }
            referenceInProvider = newsProvider.CreateContentRefOfProvider(contentReference);
            return newsProvider.ContentUnderOriginalFolderOfProvider(content);
        }

        /// <summary>
        /// Check if content is descendant of original Folder which current provider mapped to
        /// </summary>
        /// <param name="newsProvider">current provider</param>
        /// <param name="content">content need to check</param>
        /// <returns></returns>
        public static bool ContentUnderOriginalFolderOfProvider(this NewsContentProvider newsProvider, PageData content)
        {
            try
            {
                if (content == null)
                {
                    return false;
                }

                // get all children of mapped folder from global site
                var childList = newsProvider.MappedProvider.GetListChildren(true)
                    .Select(m => m.ToReferenceWithoutVersion().ToString()).ToList();
                var contentLinkString = content.ContentLink.ToReferenceWithoutVersion().ToString();

                // content is under mapped folder if content is root folder or is descendants of root folder 
                var contentIsUnderMappedFolder = childList.Contains(contentLinkString)
                                                 || Ancestors(content).Any(a => childList.Contains(a));
                return contentIsUnderMappedFolder;
            }
            catch (Exception e)
            {
                ProviderHelper.ProviderLogger.Value.Error("ContentUnderOriginalFolderOfProvider error", e);
                throw;
            }
        }

        /// <summary>
        /// Check if content is under global site or not
        /// </summary>
        /// <param name="content">content needs to check</param>
        /// <returns></returns>
        public static bool ContentIsUnderGlobal(IContent content)
        {
            try
            {
                // content is under global if its ancestors contain global id (5) or global trash (2)
                return Ancestors(content)
                           .Contains(ProviderConstant.GlobalStartPageReference.ToReferenceWithoutVersion().ToString())
                       || content.ParentLink.Equals(ProviderConstant.GlobalTrashReference);
            }
            catch (Exception e)
            {
                ProviderHelper.ProviderLogger.Value.Error("ContentIsUnderGlobal error", e);
                return false;
            }
        }

        private static IEnumerable<string> Ancestors(IContent content)
        {
            return ProviderHelper.ContentRepository.GetAncestors(content.ContentLink.ToReferenceWithoutVersion())
                .Select((x => x.ContentLink.ToReferenceWithoutVersion().ToString()));
        }

        public static ContentReference CreateContentRefOfProvider(this NewsContentProvider contentProvider,
            ContentReference contentReference, bool getlatestVersion = false)
        {
            var contentRefInProvider = contentReference.CreateWritableClone();
            contentRefInProvider.ProviderName = contentProvider.ProviderKey;
            if (getlatestVersion)
            {
                contentRefInProvider.WorkID = 0;
            }

            return contentRefInProvider;
        }

        public static ContentReference CreateOriginReference(ContentReference contentReference,
            bool getLatestVersion = false)
        {
            var contentRefInProvider = contentReference.CreateWritableClone();
            contentRefInProvider.ProviderName = string.Empty;
            if (getLatestVersion)
            {
                contentRefInProvider.WorkID = 0;
            }

            return contentRefInProvider;
        }

        /// <summary>
        /// Make sure checked content reference is a reference of current provider
        /// </summary>
        /// <param name="contentProvider"></param>
        /// <param name="contentReference"></param>
        public static void MakeSureReferenceInProvider(this NewsContentProvider contentProvider,
            ref ContentReference contentReference)
        {
            if (contentProvider.MappedProvider.FromFolder != null &&
                contentReference.CompareToIgnoreWorkID(contentProvider.MappedProvider.FromFolder))
            {
                contentReference = contentProvider.MappedProvider.ToFolder;
            }

            if (contentReference.IsContentInNewsProvider())
            {
                return;
            }

            contentReference = contentProvider.CreateContentRefOfProvider(contentReference);
        }

        public static bool IsContentInNewsProvider(this PageData content)
        {
            return IsContentInNewsProvider(content?.ContentLink);
        }

        public static bool IsContentInNewsProvider(this INewsProvider content)
        {
            return IsContentInNewsProvider(content?.ContentLink);
        }

        public static bool IsContentInNewsProvider(this ContentReference contentReference)
        {
            // every content reference of News Provider must start with 'News-'
            return contentReference.ProviderName?.StartsWith(ProviderConstant.ProviderKeyPrefix) == true;
        }
    }
}