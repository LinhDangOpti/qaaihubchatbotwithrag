using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Internal;
using EPiServer.Framework.Cache;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Provider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Helper
{
    public static class ProviderHelper
    {
        
        public static Lazy<DefaultContentProviderDatabase> DefaultContentProviderDatabaseLazy = new(() =>
            ServiceLocator.Current.GetInstance<DefaultContentProviderDatabase>());
        public static readonly Lazy<ILogger> ProviderLogger = new(() => LogManager.GetLogger(typeof(ProviderHelper)));
        public static IObjectInstanceCache LocalMemoryCache =>
            ServiceLocator.Current.GetInstance<IObjectInstanceCache>();

        public static IContentRepository ContentRepository  => ServiceLocator.Current.GetInstance<IContentRepository>();
        public static bool IsLeafContent(ContentReference contentReference)
        {
            return !HasChildren(contentReference);
        }

        /// <summary>
        /// Check if current node has children or not
        /// </summary>
        /// <param name="contentReference">checked node</param>
        /// <returns></returns>
        public static bool HasChildren(ContentReference contentReference)
        {
            try
            {
                return DefaultContentProviderDatabaseLazy.Value.CountDescendants(contentReference) > 0;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        /// <summary>
        /// Determine if content is under global site or not
        /// </summary>
        /// <param name="content">content needs to check</param>
        /// <param name="page">return page of global site</param>
        /// <returns></returns>
        public static bool ShouldCheckChangeProvider(IContent content, out PageData page)
        {
            page = content as PageData;
            return content is PageData && ProviderContentHelper.ContentIsUnderGlobal(content);
        }

        #region List helper

        /// <summary>
        /// Determine if 2 different list has different content
        /// </summary>
        /// <param name="list1">list 1 to check</param>
        /// <param name="list2">list 2 to check</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool ListIsDifferent<T>(IList<T> list1, IList<T> list2)
        {
            list1 ??= new List<T>();
            list2 ??= new List<T>();
            return list1.Except(list2).Any()
                   || list2.Except(list1).Any();
        }

        #endregion

        /// <summary>
        /// trigger an update cache version to make sure all cache of website cache is clear
        /// </summary>
        /// <param name="seconds">time delay to trigger update cache version, default = 60s</param>
        /// <returns></returns>
        public static Task TriggerContentVersionUpdateAfterTime(int seconds = 60)
        {
            return Task.Delay(seconds * 1000).ContinueWith((t) =>
            {
                ServiceLocator.Current.GetInstance<IContentCacheVersion>().UpdateVersion();
            });
        }

        /// <summary>
        /// create cloned news provider content guid
        /// </summary>
        /// <param name="contentProvider"></param>
        /// <param name="originReference">content need to create cloned guid</param>
        /// <returns>Guid for content of news provider</returns>
        public static Guid GetProviderGuid(this NewsContentProvider contentProvider, ContentReference originReference)
        {
            return new Guid($"{contentProvider.MappedProvider.ToFolder.ID:0000000000}000000000000{originReference.ID:0000000000}");
        }

        /// <summary>
        /// Get content link id from news provider guid 
        /// </summary>
        /// <param name="contentProvider"></param>
        /// <param name="newGuid">content guid of news provider</param>
        /// <returns>Corresponding Content link with guid</returns>
        public static ContentReference GetIdFromGuid(this NewsContentProvider contentProvider, Guid newGuid)
        {
            var guidString = newGuid.ToString("N");
            if (int.TryParse(guidString.Replace($"{contentProvider.MappedProvider.ToFolder.ID}", ""), out var id))
            {
                return new ContentReference(id)
                {
                    ProviderName = contentProvider.ProviderKey
                };
            }
            return ContentReference.EmptyReference;
        }

        /// <summary>
        /// Create news content provider content reference
        /// </summary>
        /// <param name="newsContentProvider"></param>
        /// <param name="contentReference">content reference need to create news provider content reference</param>
        /// <returns>Content reference of news provider</returns>
        public static ContentReference CreateProviderContentReference(this NewsContentProvider newsContentProvider, ContentReference contentReference)
        {
            var cloneContentLink = contentReference.CreateWritableClone();
            cloneContentLink.ProviderName = newsContentProvider.ProviderKey;
            return cloneContentLink;
        }
    }
}
