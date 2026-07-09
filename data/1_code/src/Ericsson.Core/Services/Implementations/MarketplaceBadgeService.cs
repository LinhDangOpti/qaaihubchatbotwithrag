using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find.Helpers;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Dds;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Services.Implementations
{
    public class MarketplaceBadgeService : IMarketplaceBadgeService
    {
        private const string _cacheKey = "MarketplaceBadge_all_published";
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentModelUsage _contentModelUsage;
        private readonly IContentLoader _contentLoader;
        private readonly UrlResolver _urlHelper;
        private readonly IWebsiteLogger _logger;
        private readonly IWebsiteCache _websiteCache;
        private readonly IBaseDdsService<ProductCatalogConfig> _ddsService;
        private readonly IContentRepository _contentRepository;
        private readonly SiteSettingsPage _siteSettings;

        public MarketplaceBadgeService(
            IContentTypeRepository contentTypeRepository,
            IContentModelUsage contentModelUsage,
            IContentLoader contentLoader,
            UrlResolver urlHelper,
            IWebsiteLogger logger,
            IBaseDdsService<ProductCatalogConfig> ddsService,
            IContentRepository contentRepository,
            ICachingProviderFactory cachingProviderFactory)
        {
            _contentTypeRepository = contentTypeRepository;
            _contentModelUsage = contentModelUsage;
            _contentLoader = contentLoader;
            _urlHelper = urlHelper;
            _logger = logger;
            _websiteCache = cachingProviderFactory.Create();
            _ddsService = ddsService;
            _contentRepository = contentRepository;

            //get site settings
            var ddsConfigurations = _ddsService.ListAll().FirstOrDefault();
            if (ddsConfigurations != null)
            {
                _siteSettings = _contentRepository.Get<SiteSettingsPage>(new ContentReference(ddsConfigurations.SiteSettingPageId));
            }
        }

        public Dictionary<string, BadgeViewModel> GetAllBadges()
        {
            if (_websiteCache.TryGet(_cacheKey, out Dictionary<string, BadgeViewModel> cachedData))
            {
                return cachedData;
            }

            try
            {
                Dictionary<string, BadgeViewModel> freshData = _contentModelUsage
                    .ListContentOfContentType(_contentTypeRepository.Load<BadgeTagPage>())
                    .Select(x => _contentLoader.Get<BadgeTagPage>(x.ContentLink.ToReferenceWithoutVersion()))
                    .Where(i => !i.IsDeleted && i.CheckPublishedStatus(PagePublishedStatus.Published) && !string.IsNullOrEmpty(i.UniqueId))
                    .DistinctByImpl(i => i.UniqueId)
                    .ToDictionary(x => x.UniqueId, x =>
                    {
                        var vm = new BadgeViewModel
                        {
                            ContentLinkId = x.ContentLink.ID,
                            Id = x.UniqueId,
                            Name = x.Heading,
                            AltText = x.AltText,
                            Tooltip = x.Tooltip,
                            Weight = x.Weight,
                            LastUpdatedDate = x.Changed
                        };

                        if (!ContentReference.IsNullOrEmpty(x.Icon))
                        {
                            var iconUrl = _urlHelper.GetUrl(x.Icon);
                            if (!string.IsNullOrEmpty(iconUrl))
                            {
                                vm.Icon = new Uri(iconUrl, UriKind.RelativeOrAbsolute);
                            }
                        }

                        if (!ContentReference.IsNullOrEmpty(x.MainImage))
                        {
                            var imageUrl = _urlHelper.GetUrl(x.MainImage);
                            if (!string.IsNullOrEmpty(imageUrl))
                            {
                                vm.Image = new Uri(imageUrl, UriKind.RelativeOrAbsolute);
                            }
                        }

                        return vm;
                    });

                _websiteCache.Insert(_cacheKey, freshData, _websiteCache.GetCacheEvictionPolicy(new[] {
                    _siteSettings?.MarketplacePagesContainer,
                }, null));

                return freshData;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error when trying to load all marketplace badges into memory.");
                throw;
            }
        }

        public List<BadgeViewModel> GetBadgesByIds(IEnumerable<string> badgeIds)
        {
            if (badgeIds == null || !badgeIds.Any())
            {
                return new List<BadgeViewModel>();
            }

            Dictionary<string, BadgeViewModel> allBadges = GetAllBadges();
            return badgeIds.Where(badgeId => allBadges.ContainsKey(badgeId)).Select(badgeId => allBadges[badgeId]).ToList();
        }

        public int CalculateTotalWeight(IEnumerable<string> badgeIds)
        {
            var badges = GetBadgesByIds(badgeIds);

            var total = badges.Any() ? badges.Sum(x => x.Weight) + badges.Count : 0;

            return total;
        }
    }
}