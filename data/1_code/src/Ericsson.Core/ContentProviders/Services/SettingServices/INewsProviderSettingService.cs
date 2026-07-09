using EPiServer.Core;
using Ericsson.Core.ContentProviders.Models;
using System.Collections.Generic;

namespace Ericsson.Core.ContentProviders.Services.SettingServices
{
    /// <summary>
    /// news provider settings services
    /// </summary>
    public interface INewsProviderSettingService
    {
        /// <summary>
        /// get news provider setting directly from db
        /// </summary>
        /// <param name="settingId">specific setting page which stores news provider config</param>
        /// <returns></returns>
        public INewsProviderSetting GetNewsProviderSettingFromDb(int settingId);
        
        /// <summary>
        /// get news provider setting in memory cache and created if needed
        /// </summary>
        /// <param name="settingId">specific setting page which stores news provider config</param>
        /// <param name="createIfNotExisted">if true, create cache from database correspond with setting id</param>
        /// <returns></returns>
        public INewsProviderSetting GetCacheNewsProviderSetting(int settingId, bool createIfNotExisted = true);
        
        /// <summary>
        /// refresh cache news provider settings of setting page
        /// </summary>
        /// <param name="settingId">specific setting page which stores news provider config</param>
        /// <param name="setting">update news provider setting data</param>
        public void UpdateNewsProviderSetting(int settingId, INewsProviderSetting setting);
        
        /// <summary>
        /// Check if language of cache setting data vs database settings data has been change
        /// </summary>
        /// <param name="settingId">specific setting page which stores news provider config</param>
        /// <param name="updatedLang">list change language between cache data and database data</param>
        /// <returns></returns>
        public bool LanguageIsUpdated(int settingId, out IList<string> updatedLang);
        
        /// <summary>
        /// Check if language of cache setting data vs database settings data has been change
        /// </summary>
        /// <param name="settingId">specific setting page which stores news provider config</param>
        /// <param name="updatedTypes">list change allow types between cache data and database data</param>
        /// <returns></returns>
        public bool IsAvailableTypeUpdate(int settingId, out IList<ContentReference> updatedTypes);
        
        /// <summary>
        /// Check if language of cache setting data vs database settings data has been change
        /// </summary>
        /// <param name="settingId">specific setting page which stores news provider config</param>
        /// <param name="updateMarketList">list change allow market tags between cache data and database data</param>
        /// <returns></returns>
        public bool MarketTagIsUpdate(int settingId, out IList<ContentReference> updateMarketList);
        
        /// <summary>
        /// Get enable language list from cache news provider setting
        /// </summary>
        /// <param name="settingId">specific setting page which stores news provider config</param>
        /// <returns></returns>
        public IList<string> GetLanguageFromCacheSetting(int settingId);
        
        /// <summary>
        /// Get enable language list of specific news provider setting
        /// </summary>
        /// <param name="settingsPage">specific setting page which stores news provider config</param>
        /// <returns></returns>
        public IList<string> GetLanguageFromSetting(INewsProviderSetting settingsPage);

    }
}
