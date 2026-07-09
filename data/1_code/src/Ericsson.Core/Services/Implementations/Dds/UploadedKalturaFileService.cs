using EPiServer.Data;
using EPiServer.Data.Dynamic;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Services.Implementations.Dds
{
    /// <summary>
    /// Serivce used to manage files on Kaltura
    /// </summary>
    public class UploadedKalturaFileService: IUploadedKalturaFileService
    {
        private readonly IWebsiteCache _websiteCache;
        private const string GetAllItemsCacheKeyFormat = "uploadedKalturaFileService_{0}_GetAllItems";

        public UploadedKalturaFileService(ICachingProviderFactory cachingProviderFactory)
        {
            _websiteCache = cachingProviderFactory.Create();
        }

        public DynamicDataStore GetStore()
        {
            return DynamicDataStoreFactory.Instance.CreateStore(typeof(UploadedKalturaFile));
        }

        public Identity Save(UploadedKalturaFile item)
        {
            using var store = GetStore();
            _websiteCache.Remove(AllItemsCacheKey(item.UserName));
            return store.Save(item);
        }

        public IList<UploadedKalturaFile> GetAllItems(string userName, string currentId = "")
        {
            var cacheKey = AllItemsCacheKey(userName);
            var items = _websiteCache.Get(cacheKey) as List<UploadedKalturaFile>;

            if (items == null)
            {
                using var store = GetStore();
                items = store.Find<UploadedKalturaFile>("UserName", userName).OrderBy(obj => obj.Name).ToList();

                // try to get data for the given kaltura if any
                if (!string.IsNullOrEmpty(currentId) && !items.Any(i => i.KalturaId.Equals(currentId, StringComparison.InvariantCultureIgnoreCase)))
                {
                    items.AddRange(store.Find<UploadedKalturaFile>("KalturaId", currentId));
                }

                _websiteCache.Insert(cacheKey, items, _websiteCache.GetCacheEvictionPolicy());
            }
            return items;
        }

        public UploadedKalturaFile Get(string id)
        {
            using var store = GetStore();
            return store.Load<UploadedKalturaFile>(Identity.Parse(id));
        }

        public void Delete(string id)
        {
            var kalturaFile = Get(id);
            Delete(kalturaFile?.Id);
        }

        public void Delete(Identity id)
        {
            using var store = GetStore();
            if (id != null) store.Delete(id);
        }

        private string AllItemsCacheKey(string userName)
        {
            if(!string.IsNullOrEmpty(userName))
                return string.Format(GetAllItemsCacheKeyFormat, userName.ToLower());

            return string.Empty;
        }
    }
}