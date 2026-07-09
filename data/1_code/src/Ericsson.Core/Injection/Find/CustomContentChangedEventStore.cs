using EPiServer;
using EPiServer.Core;
using EPiServer.Data;
using EPiServer.Find.Cms;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Core.Injection.Find
{
    /// <summary>
    /// Custom changed event store of find index due to multiple instance issues while updating index, content of other instances is still get from cache, which causes the data is not latest => content index is not updated
    /// </summary>
    public class CustomContentChangedEventStore : ContentChangedEventStore
    {
        private readonly IContentCacheRemover _contentCacheRemover;
        private readonly IWebsiteLogger _websiteLogger;
        public CustomContentChangedEventStore(
            EventedIndexingSettings eventedIndexingSettings,
            DataAccessOptions dataAccessOptions,
            IContentCacheRemover contentCacheRemover,
            IWebsiteLogger websiteLogger
            ) : base(eventedIndexingSettings, dataAccessOptions)
        {
            _contentCacheRemover = contentCacheRemover;
            _websiteLogger = websiteLogger;
        }

        public override IEnumerable<IndexingQueueReference> LoadItems(int numerOfItems)
        {
            try
            {
                var indexingQueueReferences = base.LoadItems(numerOfItems).ToList();
                if (!indexingQueueReferences.Any())
                {
                    return indexingQueueReferences;
                }
                // every time we index content, make sure we getting latest content from database, by remove it's cache
                _contentCacheRemover.Remove(indexingQueueReferences.Select(m => m.Item).DistinctBy(m => m.ID));
                Thread.Sleep(800);

                return indexingQueueReferences;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "LoadItems fail");
                return new List<IndexingQueueReference>(0);
            }
        }

        public override void Delete(IEnumerable<IndexingQueueReference> contentToIndexSet)
        {
            var contentIndexed = contentToIndexSet.ToList();
            base.Delete(contentIndexed);
            if (contentIndexed.Any())
            {
                // clear cache in background after 5s
                SaveIndexedContentAndUpdateCacheVersion(contentIndexed);
            }
        }


        #region Private

        /// <summary>
        /// Raise update content version every 5 seconds after index running,
        /// this update version will clear all cache of WebsiteCache using content version as master keys
        /// to make sure every function of WebsiteCache using cache should get latest contents
        /// </summary>
        /// <param name="indexedItems"></param>
        private async Task SaveIndexedContentAndUpdateCacheVersion(List<IndexingQueueReference> indexedItems)
        {
            try
            {
                //CreateOrUpdateIndexedStore(indexedItems);
                //_websiteLogger.Information($"SaveIndexedContentAndUpdateCacheVersion save items to DDS {string.Join(", ", indexedItems.Select(m => m.Item.ID))}");
                // trigger update cache version after items are indexed
                await Task.Delay(5000);
                ServiceLocator.Current.GetInstance<IContentCacheVersion>().UpdateVersion();
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "SaveIndexedContentAndUpdateCacheVersion error");
            }
        }

        #endregion
    }
}
