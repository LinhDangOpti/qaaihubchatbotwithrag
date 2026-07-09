using EPiServer.Core;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.PropertyDefinition;
using Ericsson.Core.ContentProviders.Provider;
using Ericsson.Core.Models.Pages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.ContentProviders.Helper
{
    public static class ProviderSettingHelper
    {
        /// <summary>
        /// get all provider setting of Setting Page
        /// </summary>
        /// <param name="settingsPage">special setting page to get provider setting</param>
        /// <returns></returns>
        public static IList<IMappedProvider> GetProviderMapping(SiteSettingsPage settingsPage)
        {
            var providerList = settingsPage
                ?.ProvidersMapped?.OfType<IMappedProvider>()?.ToList() ?? new List<IMappedProvider>(0);
            foreach (var mappingProviderProperty in providerList.Where(m => m.ChildrenReferences?.Any() == true))
            {
                mappingProviderProperty.ChildrenReferences = mappingProviderProperty.ChildrenReferences.Select(m =>
                {
                    var cloneRef = m.CreateWritableClone();
                    cloneRef.ProviderName = string.Empty;
                    return cloneRef;
                }).ToList();
            }
            return providerList;
        }
        /// <summary>
        /// Get all created-news provider
        /// </summary>
        /// <param name="settingsPage">special setting to get providers</param>
        /// <returns></returns>
        public static List<NewsContentProvider> GetAllNewsProviders(SiteSettingsPage settingsPage = null)
        {
            try
            {
                var providerManager = ServiceLocator.Current.GetInstance<IContentProviderManager>();
                var results = new List<NewsContentProvider>();
                providerManager.ProviderMap.Iterate(provider =>
                {
                    // get all news provider has been created that has setting id equal to setting param
                    if (provider is NewsContentProvider newsContentProvider
                        && (settingsPage == null || newsContentProvider.OwnerSettingPageId == settingsPage.ContentLink.ID))
                    {
                        results.Add(newsContentProvider);
                    }
                });
                return results;
            }
            catch (Exception e)
            {
                ProviderHelper.ProviderLogger.Value.Error("error when get all provider", e);
                return new List<NewsContentProvider>(0);
            }
        }

    }
}
