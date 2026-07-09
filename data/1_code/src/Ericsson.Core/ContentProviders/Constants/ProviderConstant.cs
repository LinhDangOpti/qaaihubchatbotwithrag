using EPiServer.Core;
using EPiServer.Framework.Cache;
using Ericsson.Core.Models.Pages;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.ContentProviders.Constants
{
    public static class ProviderConstant
    {
        static ProviderConstant()
        {
            InstanceId = new Guid();
        }
        
        /// <summary>
        /// this represent for instance id of each server instance (unique for multiple instances)
        /// </summary>
        public static readonly Guid InstanceId;

        /// <summary>
        /// News provider prefix
        /// </summary>
        public const string ProviderKeyPrefix = "News-";

        /// <summary>
        /// Global start page reference, 5 as default of cms
        /// </summary>
        public static ContentReference GlobalStartPageReference = new(5);
        
        /// <summary>
        /// Global trash reference, 2 as default of cms
        /// </summary>
        public static ContentReference GlobalTrashReference = new(2);

        /// <summary>
        /// global start page master language
        /// </summary>
        public static string GlobalStartPageMasterLanguage = "en";

        /// <summary>
        /// Specific types that can be clone to mini sites
        /// </summary>
        public static IEnumerable<Type> AcceptedContentTypes = new List<Type>()
            { typeof(PlaceholderPage),typeof(SiteSettingsPage) };

        /// <summary>
        /// key present state of current instance should index content of news provider or not
        /// </summary>
        public const string NewsProviderDisableIndexCacheKey = "news_provider_should_index_key";

        /// <summary>
        /// news provider available language cache that can be cloned to mini sites
        /// </summary>
        public const string NewsProviderAvailableLanguageCacheKey = "news_provider_available_lang";
        
        /// <summary>
        /// news provider setting page cache of specific site settings
        /// </summary>
        public const string NewsProviderSettingCacheKey = "news_provider_setting_lang";
        
        /// <summary>
        /// news provider available content types that can be cloned to mini sites
        /// </summary>
        public const string NewsProviderAvailableTypeCacheKey = "news_provider_available_type";

        /// <summary>
        /// News Provider index cache policy, default is 10 minutes and cache timeout type: absolute
        /// </summary>
        public static CacheEvictionPolicy NewsProviderIndexCacheEvictionPolicy =
            new(TimeSpan.FromMinutes(10), CacheTimeoutType.Absolute);

    }
}
