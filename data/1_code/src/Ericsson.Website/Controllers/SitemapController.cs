using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Cache;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Schedulers.SiteMap.Helpers;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Mvc;
using System;
using Ericsson.Core.Services.Implementations.Caching;
using static Ericsson.Core.Global;

namespace Ericsson.Website.Controllers
{
    /// <summary>
    /// Handle requests to sitemap feature.
    /// </summary>
    public class SitemapController : Controller
    {
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteCache _websiteCache;
        private readonly IWebsiteLogger _logger;
        private readonly ISitemapXmlGenerator _sitemapGenerator;
        private readonly ISettingRepository _settingRepository;

        public SitemapController(ICachingProviderFactory cachingProviderFactory)
        {
            _websiteCache = cachingProviderFactory.Create();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _sitemapGenerator = ServiceLocator.Current.GetInstance<ISitemapXmlGenerator>();
            _settingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();
        }

        [Route("sitemap.xml")]
        public ActionResult Index()
        {
            // Only process sitemap.xml if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature, Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.ExternalSitemapFileCacheKey, siteDefinition.Id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information("Getting sitemap.xml from cache.");
                    }
                    else
                    {
                        // If sitemap.xml file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapFileFromMedia(true);
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<XmlFile>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap will never expired, it should be flushed when new sitemap file is generated.
                        if (fileContent != null)
                        {
                            _logger.Information("Inserting sitemap.xml into cache.");
                            _websiteCache.Insert(cacheKey, fileContent, CacheEvictionPolicy.Empty);
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    else
                        return NotFound();
                }
                else
                {
                    _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                    return NotFound();
                }
            }
            else
            {
                _logger.Information("Sitemap feature is not enabled in site settings.");
                return NotFound();
            }
        }

        /// <summary>
        /// Retrieve the sitemap xml file by file name for the case the site has multiple sitemap files.
        /// This route was created because we cannot use full path to xml file in media library (sitemap file need to be on the root path, other wise the url they can list will be limited to the url on the same path, or child paths).
        /// </summary>
        /// <param name="name">The individual sitemap's file name.</param>
        /// <returns></returns>
        [Route("sitemap-{id}.xml")]
        public ActionResult MultipleSitemap(string id)
        {
            // Only process sitemap_{id}.xml (manually uploaded) if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature,
                Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.MultipleExternalSitemapFileCacheKey, siteDefinition.Id, id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information($"Getting sitemap-{id}.xml from cache.");
                    }
                    else
                    {
                        // If sitemap_{id}.xml file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapFileFromMedia(id, true);
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<GenericMedia>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap_{name} will never expired, it should be flushed when the sitemap_index.xml is updated.
                        if (fileContent != null)
                        {
                            _logger.Information($"Inserting sitemap-{id}.xml into cache.");

                            // This cache depends on the cache for sitemap index file (sitemap_index.xml). It should be flushed when sitemap_index.xml file changed.
                            var masterCacheKey = string.Format(SitemapXmlGenerator.ExternalSitemapIndexFileCacheKey, siteDefinition.Id);
                            _websiteCache.Insert(cacheKey, fileContent, new CacheEvictionPolicy(new[] { masterCacheKey }));
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    else
                        return NotFound();
                }
                else
                {
                    _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                    return NotFound();
                }

            }
            else
            {
                _logger.Information("Sitemap feature is not enabled in site settings.");
                return NotFound();
            }
        }

        [Route("sitemap-index.xml")]
        public ActionResult SitemapIndex()
        {
            // Only process sitemap_index.xml if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature, Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.ExternalSitemapIndexFileCacheKey, siteDefinition.Id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information("Getting sitemap-index.xml from cache.");
                    }
                    else
                    {
                        // If sitemap-index.xml file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapIndexFileFromMedia(true);
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<GenericMedia>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap will never expired, it should be flushed when new sitemap-index.xml file is generated.
                        if (fileContent != null)
                        {
                            _logger.Information("Inserting sitemap-index.xml into cache.");
                            _websiteCache.Insert(cacheKey, fileContent, CacheEvictionPolicy.Empty);
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    else
                        return NotFound();
                }
                else
                {
                    _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                    return NotFound();
                }
            }
            else
            {
                _logger.Information("Sitemap feature is not enabled in site settings.");
                return NotFound();
            }
        }

        #region Internal Sitemap

        [Route("internal-sitemap.xml")]
        public ActionResult InternalSitemap()
        {
            // Only process sitemap.xml if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature, Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.InternalSitemapFileCacheKey, siteDefinition.Id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information("Getting internal-sitemap.xml from cache.");
                    }
                    else
                    {
                        // If sitemap.xml file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapFileFromMedia(false);
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<XmlFile>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap will never expired, it should be flushed when new sitemap file is generated.
                        if (fileContent != null)
                        {
                            _logger.Information("Inserting internal-sitemap.xml into cache.");
                            _websiteCache.Insert(cacheKey, fileContent, CacheEvictionPolicy.Empty);
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    else
                        return NotFound();
                }
                else
                {
                    _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                    return NotFound();
                }
            }
            else
            {
                _logger.Information("Sitemap feature is not enabled in site settings.");
                return NotFound();
            }
        }

        [Route("internal-sitemap-{id}.xml")]
        public ActionResult MultipleInternalSitemap(string id)
        {
            // Only process sitemap_{id}.xml (manually uploaded) if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature,
                Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.MultipleInternalSitemapFileCacheKey, siteDefinition.Id, id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information($"Getting internal-sitemap-{id}.xml from cache.");
                    }
                    else
                    {
                        // If sitemap_{id}.xml file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapFileFromMedia(id, false);
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<GenericMedia>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap_{name} will never expired, it should be flushed when the sitemap_index.xml is updated.
                        if (fileContent != null)
                        {
                            _logger.Information($"Inserting internal-sitemap-{id}.xml into cache.");

                            // This cache depends on the cache for sitemap index file (sitemap_index.xml). It should be flushed when sitemap_index.xml file changed.
                            var masterCacheKey = string.Format(SitemapXmlGenerator.InternalSitemapIndexFileCacheKey, siteDefinition.Id);
                            _websiteCache.Insert(cacheKey, fileContent, new CacheEvictionPolicy(new[] { masterCacheKey }));
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    else
                        return NotFound();
                }
                else
                {
                    _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                    return NotFound();
                }

            }
            else
            {
                _logger.Information("Sitemap feature is not enabled in site settings.");
                return NotFound();
            }
        }

        [Route("internal-sitemap-index.xml")]
        public ActionResult InternalSitemapIndex()
        {
            // Only process sitemap_index.xml if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature, Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.InternalSitemapIndexFileCacheKey, siteDefinition.Id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information("Getting internal-sitemap-index.xml from cache.");
                    }
                    else
                    {
                        // If sitemap-index.xml file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapIndexFileFromMedia(false);
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<GenericMedia>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap will never expired, it should be flushed when new internal-sitemap-index.xml file is generated.
                        if (fileContent != null)
                        {
                            _logger.Information("Inserting internal-sitemap-index.xml into cache.");
                            _websiteCache.Insert(cacheKey, fileContent, CacheEvictionPolicy.Empty);
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    else
                        return NotFound();
                }
                else
                {
                    _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                    return NotFound();
                }
            }
            else
            {
                _logger.Information("Sitemap feature is not enabled in site settings.");
                return NotFound();
            }
        }

        #endregion

        #region Marketplace Sitemap

        [Route("marketplace-sitemap.xml")]
        public ActionResult MarketplaceSitemap()
        {
            // Only process marketplace-sitemap.xml if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature, Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.MarketplaceSitemapFileCacheKey, siteDefinition.Id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information("Getting marketplace-sitemap.xml from cache.");
                    }
                    else
                    {
                        // If marketplace-sitemap file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapFileFromMedia(false, true);
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<XmlFile>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap will never expired, it should be flushed when new sitemap file is generated.
                        if (fileContent != null)
                        {
                            _logger.Information("Inserting marketplace-sitemap.xml into cache.");
                            _websiteCache.Insert(cacheKey, fileContent, CacheEvictionPolicy.Empty);
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    else
                        return NotFound();
                }
                else
                {
                    _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                    return NotFound();
                }
            }
            else
            {
                _logger.Information("Sitemap feature is not enabled in site settings.");
                return NotFound();
            }
        }


        [Route("news-sitemap.xml")]
        public ActionResult NewsSitemap()
        {
            // Only process news-sitemap.xml if the feature is enabled in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && string.Equals(siteSettings.SitemapFeature, Sitemaps.Enable, StringComparison.InvariantCultureIgnoreCase))
            {
                var siteDefinition = _settingRepository.CurrentSite;
                if (siteDefinition != null)
                {
                    var cacheKey = string.Format(SitemapXmlGenerator.NewsSitemapFileCacheKey, siteDefinition.Id);
                    byte[] fileContent;

                    if (_websiteCache.TryGet(cacheKey, out fileContent))
                    {
                        _logger.Information("Getting news-sitemap.xml from cache.");
                    }
                    else
                    {
                        // If news-sitemap.xml file does not exist in the cache, retrieve it from media library
                        var sitemapRef = _sitemapGenerator.GetSitemapFileFromMediaForNews();
                        if (sitemapRef != null && sitemapRef != ContentReference.EmptyReference)
                        {
                            var sitemapFile = _contentRepository.Get<XmlFile>(sitemapRef);
                            fileContent = sitemapFile.ConvertToBytes();
                        }

                        // The cache for sitemap will never expired, it should be flushed when new sitemap file is generated.
                        if (fileContent != null)
                        {
                            _logger.Information("Inserting news-sitemap.xml into cache.");
                            _websiteCache.Insert(cacheKey, fileContent, CacheEvictionPolicy.Empty);
                        }
                    }

                    if (fileContent != null)
                        return File(fileContent, "application/xml");
                    return NotFound();
                }
                _logger.Error("Site definition could not be located base on the request, please check the 'Managed Websites' section in Admin mode.");
                return NotFound();
            }
            _logger.Information("Sitemap feature is not enabled in site settings.");
            return NotFound();
        }

        #endregion
    }
}