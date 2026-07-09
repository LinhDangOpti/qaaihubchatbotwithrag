using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Framework.Cache;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.ContentProviders.PropertyDefinition;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.ContentProviders.Services.SettingServices;

[ServiceConfiguration(typeof(INewsProviderSettingService))]
public class NewsProviderSettingService : INewsProviderSettingService
{
    private readonly IObjectInstanceCache _memoryInstanceCache;

    private readonly IContentRepository _contentRepository;
    private readonly ILanguageBranchRepository _languageBranchRepository;
    public NewsProviderSettingService(IObjectInstanceCache memoryInstanceCache, IContentRepository contentRepository, ILanguageBranchRepository languageBranchRepository)
    {
        _memoryInstanceCache = memoryInstanceCache;
        _contentRepository = contentRepository;
        _languageBranchRepository = languageBranchRepository;
    }

    public INewsProviderSetting GetNewsProviderSettingFromDb(int settingId)
    {
        return _contentRepository.TryGet<SiteSettingsPage>(
            new ContentReference(settingId),
            out var settingsPage)
            ? settingsPage
            : new SiteSettingsPage();
    }

    public INewsProviderSetting GetCacheNewsProviderSetting(int siteSettingId, bool createIfNotExisted = true)
    {
        try
        {
            var cacheKey = $"{ProviderConstant.NewsProviderSettingCacheKey}_{siteSettingId}";
            if (_memoryInstanceCache.TryGet<INewsProviderSetting>(cacheKey, ReadStrategy.Immediate,
                    out var cachedData))
            {
                return cachedData;
            }

            cachedData = GetNewsProviderSettingFromDb(settingId: siteSettingId);

            UpdateNewsProviderSetting(siteSettingId, cachedData);

            return cachedData;
        }
        catch (Exception e)
        {
            ProviderHelper.ProviderLogger.Value.Error("GetAvailableLanguageFromCache error", e);
            return new SiteSettingsPage();
        }
    }

    public void UpdateNewsProviderSetting(int settingId, INewsProviderSetting setting)
    {
        var cacheKey = $"{ProviderConstant.NewsProviderSettingCacheKey}_{settingId}";
        _memoryInstanceCache.Insert(cacheKey, setting, CacheEvictionPolicy.Empty);
    }

    /// <summary>
    /// Check if new setting from setting page is update languages setting or not
    /// </summary>
    /// <param name="settingId">updated setting page</param>
    /// <param name="updatedLang">update languages</param>
    /// <returns></returns>
    public bool LanguageIsUpdated(int settingId, out IList<string> updatedLang)
    {
        var settingCache = GetCacheNewsProviderSetting(settingId);
        var oldLanguageList = GetLanguageFromSetting(settingCache);

        var dbSetting = GetNewsProviderSettingFromDb(settingId);
        var settingPageLanguages = GetLanguageFromSetting(dbSetting);
        updatedLang = settingPageLanguages;
        return ProviderHelper.ListIsDifferent(oldLanguageList, settingPageLanguages);
    }

    /// <summary>
    /// Check if setting page is updated available types for provider or not
    /// </summary>
    /// <param name="settingId">updated setting page</param>
    /// <param name="updatedtypes">the updated types with previous version</param>
    /// <returns></returns>
    public bool IsAvailableTypeUpdate(int settingId, out IList<ContentReference> updatedtypes)
    {
        var oldAvailableType = GetCacheNewsProviderSetting(settingId)?.AvailableTypesReferences;

        updatedtypes = GetNewsProviderSettingFromDb(settingId).AvailableTypesReferences ?? new List<ContentReference>();
        return ProviderHelper.ListIsDifferent(oldAvailableType, updatedtypes);
    }

    public bool MarketTagIsUpdate(int settingId, out IList<ContentReference> updateMarketList)
    {
        var oldAvailableType = GetCacheNewsProviderSetting(settingId)?.AvailableMarketsReferences;

        updateMarketList = GetNewsProviderSettingFromDb(settingId).AvailableMarketsReferences ?? new List<ContentReference>();
        return ProviderHelper.ListIsDifferent(oldAvailableType, updateMarketList);
    }

    public IList<string> GetLanguageFromCacheSetting(int settingId)
    {
        var settings = GetCacheNewsProviderSetting(settingId);
        return GetLanguageFromSetting(settings);
    }

    public IList<string> GetLanguageFromSetting(INewsProviderSetting settingsPage)
    {
        var value = settingsPage?.ProviderLanguageList?.Split(",")
            ?.Where(m => !string.IsNullOrWhiteSpace(m)).ToList() ?? new List<string>();
        if (!value.Contains(ProviderLanguageSlectionFactory.AllLanguage))
        {
            return value;
        }
        {
            var languageBranch = _languageBranchRepository.ListEnabled()
                .Select(m => m.LanguageID);
            return languageBranch.ToList();
        }
    }
}