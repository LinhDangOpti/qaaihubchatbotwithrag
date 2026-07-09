using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Web.Mvc.Html;
using EPiServer.Web.Routing;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Globalization;
using Ericsson.Core.Models.EpiFinds;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.WebApi.Models.RelatedContents;
using Global = Ericsson.Core.Global;

namespace Ericsson.Website.WebApi.Controllers
{
    /// <summary>
    /// API controller for listing contents via ajax calls.
    /// </summary>
    /// <seealso cref="Ericsson.Website.WebApi.Controllers.BaseApiController" />
    public class ContentListingApiController : BaseApiController
    {
        /// <summary>
        /// The find helper instance
        /// </summary>
        private readonly IFindHelper _findHelper;
        private readonly IContentRepository _contentRepository;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly ISettingRepository _settingRepository;

        /// <summary>
        /// The website cache instance
        /// </summary>
        private readonly IWebsiteCache _websiteCache;
        private readonly IGlobalizationService _globalizationService;
        private readonly IContentLanguageAccessor _contentLanguageAccessor;

        public ContentListingApiController(
            IFindHelper findHelper,
            IContentRepository contentRepository,
            IContentTypeRepository contentTypeRepository,
            ISettingRepository settingRepository,
            IGlobalizationService globalizationService,
            IContentLanguageAccessor contentLanguageAccessor,
            ICachingProviderFactory cachingProviderFactory)
        {
            _findHelper = findHelper;
            _contentRepository = contentRepository;
            _contentTypeRepository = contentTypeRepository;
            _settingRepository = settingRepository;
            _websiteCache = cachingProviderFactory.Create();
            _globalizationService = globalizationService;
            _contentLanguageAccessor = contentLanguageAccessor;
        }

        /// <summary>
        /// Gets top 6 <see cref="BlogPostPage"/>s related to an author. This method is used by <see cref="ContributorPage"/>.
        /// </summary>
        /// <param name="lang">The language to get BlogPost for.</param>
        /// <param name="authorId">The author Id.</param>
        [Route("api/getAuthorRelatedContentPages")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetAuthorRelatedContentPages(string lang, int authorId)
        {
            var cacheKey =
                $"ContentListingApiController.GetAuthorRelatedContentPages_language:{lang}_author:{authorId}";

            ListWithPagingModel<BlogPostModel> apiPageModel;

            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<BlogPostModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);

                // Set culture of current thread
                try
                {
                    _contentLanguageAccessor.SetPreferredCulture(lang);
                }
                catch (Exception)
                {
                    // Do nothing as this block is used to prevent exception.
                }

                // Execute Find lookup.
                var findResult = _findHelper.GetAuthorRelatedContentPages(authorId, languageInfo);

                // Construct model base on return list
                apiPageModel = findResult.ToApiModel(x=> ModelConversionHelper.ConvertAuthorRelatedPageForWebApi(x, true));

                // Set the status of request
                apiPageModel.Result = true;

                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
            }

            return Ok(apiPageModel);
        }

        /// <summary>
        /// Get <see cref="ListablePage"/>s from given a root page's id and Category tags and ContentType tags
        /// </summary>
        /// <param name="id">The ListablePage's id to get related pages</param>
        /// <param name="cats">The category tags</param>
        /// <param name="types">The content type tags</param>
        /// <param name="lang">The language to get ListablePage for</param>
        /// <param name="size">Number of ListablePage to get</param>
        /// <param name="page">The page index</param>
        [Route("api/getListablePages")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetListablePages(int id, string cats, string types,
            string lang = "", int size = 3, int page = 0)
        {
            var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);
            var typeTagIds = types.ParseIdList().Where(i => i > 0);
            var categoryTagIds = cats.ParseIdList().Where(i => i > 0);

            // Set culture of current thread
            try
            {
                _contentLanguageAccessor.SetPreferredCulture(lang);
            }
            catch (Exception)
            {
                // Do nothing as this block is used to prevent exception.
            }

            // Execute Find lookup.
            var pages = _findHelper.GetPublicPages<ListablePage>(id, size, page, categoryTagIds, typeTagIds, languageInfo);

            // Construct model base on return list
            var apiPageModel = pages.ToApiModel(x => ModelConversionHelper.ConvertListablePageForWebApi(x));

            // Set the status of request
            apiPageModel.Result = true;

            return Ok(apiPageModel);
        }

        /// <summary>
        /// Gets the related content pages.
        /// </summary>
        /// <param name="rootNodeId">The root node identifier.</param>
        /// <param name="relatedContentSource">The source to get related content: BrightEdge, WordCloud or EpiFind.</param>
        /// <param name="currentPageId">The current page identifier.</param>
        /// <param name="currentTypeId">The current type identifier.</param>
        /// <param name="userMarket">The selected globalization market.</param>
        /// <param name="lang">The language.</param>
        /// <param name="size">The size.</param>
        /// <param name="overrideAbstractType">The abstract content type to override to current type ID</param>
        /// <returns></returns>
        [Route("api/getRelatedContentPages")]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public async Task<IActionResult> GetRelatedContentPages([FromQuery] int rootNodeId, RelatedContentSource? relatedContentSource, int currentPageId,
            int currentTypeId, string userMarket, string lang = "", int size = 3, string overrideAbstractType = "")
        {
            // NOTE: not count on the currentTypeId in cache key since a content has always its contentTypeId
            var cacheKey =
                $"ContentListingApiController.GetRelatedContentPages_rootNodeId:{rootNodeId}_currentPageId:{currentPageId}_language:{lang}_size:{size}_overideAbstractType:{overrideAbstractType}";

            if (!_contentRepository.TryGet(new ContentReference(currentPageId), out PublicContentPage publicContentPage))
                return BadRequest($"Could not get page with id: {currentPageId}.");

            // Get related content by Word Cloud, if no result found use Find instead
            var language = ContentLanguage.PreferredCulture;
            var wordCloudResults =
                await GetRelatedContentByWordCloud(publicContentPage, language, relatedContentSource, true);
            if (wordCloudResults?.Data?.Any() == true)
            {
                return Ok(wordCloudResults);
            }

            var genericType = !string.IsNullOrWhiteSpace(overrideAbstractType) ? overrideAbstractType
                : _contentTypeRepository.Load(currentTypeId)?.ModelTypeString;
            if (string.IsNullOrWhiteSpace(genericType) && string.IsNullOrWhiteSpace(overrideAbstractType))
                return BadRequest($"Could not get content type with id: {currentTypeId}.");

            var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);

            var categoryTagIds = publicContentPage.ContentTags?.Select(r => r.ID).ToArray();

            if (categoryTagIds != null && categoryTagIds.Any())
            {
                cacheKey += "_categoryTagIds:";
                cacheKey += string.Join(",", categoryTagIds);
            }

            // Need to access site settings page to determine if the content type tag is News or "Press Release"
            // If the content type tag is "News" or "Press Release", we need to include both
            var settingsPage = _settingRepository.SiteSettings;
            int[] typeTagIds;
            if (settingsPage != null && (publicContentPage.ContentTypeTag == settingsPage.NewsItemTag
                                         || publicContentPage.ContentTypeTag == settingsPage.PressReleaseTag))
            {
                typeTagIds = new[] { settingsPage.NewsItemTag.ID, settingsPage.PressReleaseTag.ID };
            }
            else
            {
                typeTagIds = ContentReference.IsNullOrEmpty(publicContentPage.ContentTypeTag) ? null : new[] { publicContentPage.ContentTypeTag.ID };
            }

            if (typeTagIds != null && typeTagIds.Any())
            {
                cacheKey += "_typeTagIds:";
                cacheKey += string.Join(",", typeTagIds);
            }

            var hashTags = publicContentPage.HashTags != null ? publicContentPage.DisplayHashTags().ToList() : null;

            if (hashTags != null && hashTags.Any())
            {
                cacheKey += "_hashTags:";
                cacheKey += string.Join(",", hashTags);
            }

            var marketListTagged = new List<int>();

            if (publicContentPage.MarketVisible != null && publicContentPage.MarketVisible.Any())
            {
                marketListTagged = publicContentPage.MarketVisible.Select(m => m.ID).ToList();

                marketListTagged = marketListTagged.Distinct().ToList();

                cacheKey += "_marketListTagged:";
                if (marketListTagged.Any())
                {
                    cacheKey += string.Join(",", marketListTagged);
                }
            }

            if (string.IsNullOrWhiteSpace(userMarket))
            {
                userMarket = settingsPage.GlobalMarketTagPage?.ID.ToString();
                if (string.IsNullOrEmpty(userMarket))
                {
                    return Ok();
                }
            }

            cacheKey += $"_userMarket:{userMarket}";

            ListWithPagingModel<ListablePageModel> apiPageModel;

            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<ListablePageModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                _contentLanguageAccessor.SetPreferredCulture(lang);
                var result = _findHelper.InvokeGenericMethod("GetRelatedContentPages", genericType,
                    new object[] { rootNodeId, currentPageId, size, categoryTagIds, typeTagIds, hashTags, marketListTagged, int.Parse(userMarket), languageInfo });

                var resultType = result.GetType();

                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(PagedResultModel<>))
                {
                    // It is not possible to cast a generic object with type parameter so we need to
                    // Get the properties of the result object & construct new PagedResultModel.
                    var totalMatching = (int)ReflectionHelpers.GetGenericObjectPropertyValue(typeof(PagedResultModel<>), result, "TotalMatching");
                    var pageSize = (int)ReflectionHelpers.GetGenericObjectPropertyValue(typeof(PagedResultModel<>), result, "PageSize");
                    var pageNumber = (int)ReflectionHelpers.GetGenericObjectPropertyValue(typeof(PagedResultModel<>), result, "PageNumber");
                    var items = ReflectionHelpers.GetGenericObjectPropertyValue(typeof(PagedResultModel<>), result, "Items");

                    var castedItemsList = ReflectionHelpers.CastGenericListPage<ListablePage>(items);

                    var pageResultModel = new PagedResultModel<ListablePage>
                    {
                        Items = castedItemsList,
                        TotalMatching = totalMatching,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };

                    apiPageModel = pageResultModel.ToApiModel(x => ModelConversionHelper.ConvertListablePageForWebApi(x, showWatermarkIcon: true));
                    apiPageModel.Result = true;

                    // Set published date string for Related Content
                    ModelConversionHelper.SetPublishedDateStringForRelatedContent(apiPageModel, pageResultModel);

                    // Insert value back to the cache with default expiry (on master cache key)
                    _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
                }
                else
                {
                    return BadRequest("Result from FindHelper is not of type PagedResultModel<T>");
                }
            }

            return Ok(apiPageModel);
        }

        /// <summary>
        /// Get related <see cref="BlogPostPage"/>s for given Blog's id bases on Category tags and Topic tags
        /// </summary>
        /// <param name="rootNodeId">Root of Container that contain blog posts</param>
        /// <param name="id">The BlogPost's id to get related posts</param>
        /// <param name="relatedContentSource">The source to get related content: BrightEdge, WordCloud or EpiFind.</param>
        /// <param name="userMarket">The selected globalization market.</param>
        /// <param name="lang">The language to get BlogPost for</param>
        /// <param name="size">Number of post to get</param>
        [Route("api/getRelatedBlogs")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public async Task<IActionResult> GetRelatedBlogs([FromQuery] int rootNodeId, [FromQuery] int id, RelatedContentSource? relatedContentSource, string userMarket, string lang = "", int size = 3)
        {
            if (!string.IsNullOrWhiteSpace(lang))
            {
                _contentLanguageAccessor.SetPreferredCulture(lang);
            }

            var blogLink = new ContentReference(id);

            if (!_contentRepository.TryGet(blogLink, out BlogPostPage blogPage))
                return BadRequest($"Could not get Blog {id}.");

            // Get related content by Word Cloud, if no result found use Find instead
            
            var language = ContentLanguage.PreferredCulture;
            var wordCloudResults =
                await GetRelatedContentByWordCloud(blogPage, language, relatedContentSource, true);
            if (wordCloudResults?.Data?.Any() == true)
            {
                return Ok(wordCloudResults);
            }
           
            // NOTE: not count on the rootNodeId in cache key, neither currentTypeId
            var cacheKey =
                $"ContentListingApiController.GetRelatedBlogs_rootNodeId:_currentPageId:{id}_currentTypeId:_language:{lang}_size:{size}";

            var categoryTagIds = blogPage.ContentTags != null ? blogPage.ContentTags.Select(r => r.ID).Distinct().ToList() : null;


            if (categoryTagIds != null && categoryTagIds.Count > 0)
            {
                cacheKey += "_categoryTagIds:";
                cacheKey += string.Join(",", categoryTagIds);
            }

            var hashTags = blogPage.HashTags != null ? blogPage.DisplayHashTags().Distinct().ToList() : null;

            if (hashTags != null && hashTags.Count > 0)
            {
                cacheKey += "_hashTags:";
                cacheKey += string.Join(",", hashTags);
            }

            var marketListTagged = new List<int>();

            if (blogPage.MarketVisible != null && blogPage.MarketVisible.Any())
            {
                marketListTagged = blogPage.MarketVisible.Select(m => m.ID).ToList();

                marketListTagged = marketListTagged.Distinct().ToList();

                cacheKey += "_marketListTagged:";
                if (marketListTagged.Any())
                {
                    cacheKey += string.Join(",", marketListTagged);
                }
            }

            if (string.IsNullOrWhiteSpace(userMarket))
            {
                var settingsPage = _settingRepository.SiteSettings;
                userMarket = settingsPage.GlobalMarketTagPage?.ID.ToString();

                if (string.IsNullOrEmpty(userMarket))
                {
                    return Ok();
                }
            }

            cacheKey += $"_userMarket:{userMarket}";

            ListWithPagingModel<BlogPostModel> apiPageModel;
            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<BlogPostModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);

                var marketSelected = 0;

                if (int.TryParse(userMarket, out int marketSelectedParse))
                {
                    marketSelected = marketSelectedParse;
                }

                var pages = _findHelper.GetRelatedBlogPosts(rootNodeId, id,
                    size, categoryTagIds, hashTags, marketListTagged, marketSelected, languageInfo);

                apiPageModel = pages.ToApiModel(x=> ModelConversionHelper.ConvertAuthorRelatedPageForWebApi(x, showWatermarkIcon: true));
                apiPageModel.Result = true;

                // Set published date string for Related Content
                ModelConversionHelper.SetPublishedDateStringForRelatedContent(apiPageModel, pages);

                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
            }
            return Ok(apiPageModel);
        }

        [Route("api/getRelatedPodcast")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetRelatedPodcast([FromQuery] int id, string userMarket, string lang = "", int size = 3)
        {
            var podcastLink = new ContentReference(id);
            PodcastPage podcastPage;
            if (!_contentRepository.TryGet(podcastLink, out podcastPage))
                return BadRequest($"Could not get podcast {id}.");

            var cacheKey =
                $"ContentListingApiController.GetRelatedPodcast_currentPageId:{id}_currentTypeId:_language:{lang}_size:{size}";

            var categoryTagIds = podcastPage.ContentTags != null ? podcastPage.ContentTags.Select(r => r.ID).Distinct().ToList() : null;

            cacheKey += "_categoryTagIds:";

            if (categoryTagIds != null && categoryTagIds.Count > 0)
                cacheKey += string.Join(",", categoryTagIds);

            var hashTags = podcastPage.HashTags != null ? podcastPage.DisplayHashTags().Distinct().ToList() : null;

            cacheKey += "_hashTags:";
            if (hashTags != null && hashTags.Count > 0)
                cacheKey += string.Join(",", hashTags);

            var marketList = new List<int>();

            if (!string.IsNullOrWhiteSpace(userMarket))
            {
                if (int.TryParse(userMarket, out var selectedMarketId))
                {
                    marketList.Add(selectedMarketId);
                }
            }

            if (podcastPage.MarketVisible != null && podcastPage.MarketVisible.Any())
            {
                var marketListInPage = podcastPage.MarketVisible.Select(m => m.ID).ToList();
                marketList.AddRange(marketListInPage);

                marketList = marketList.Distinct().ToList();

                cacheKey += "_marketList:";
                if (marketList.Any())
                {
                    cacheKey += string.Join(",", marketList);
                }
            }

            ListWithPagingModel<PublicContentModel> apiPageModel;
            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<PublicContentModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);

                // Set culture of current thread
                try
                {
                    _contentLanguageAccessor.SetPreferredCulture(lang);
                }
                catch (Exception)
                {
                    // Do nothing as this block is used to prevent exception.
                }

                var pages = _findHelper.GetRelatedPodcast(id, podcastPage.SeriesTag?.ID ?? -1, size, categoryTagIds, hashTags, marketList, languageInfo, podcastPage.EpisodeNumber);

                apiPageModel = pages.ToApiModel(page => ModelConversionHelper.ConvertPublicContentPageForWebApi(page));
                apiPageModel.Result = true;

                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
            }
            return Ok(apiPageModel);
        }

        #region Channel Partner List

        [Route("api/getProductAreas")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetProductAreaList()
        {
            List<DropDownModel> productAreas = new List<DropDownModel>();

            var container = _settingRepository.SiteSettings.ProductAreaTagContainer;

            if (container != null)
            {
                var pages = _contentRepository.GetChildren<SystemTagPage>(container);
                productAreas.AddRange(pages.Select(page => new DropDownModel { Text = page.Name, Value = page.PageLink.ID.ToString() }));
            }

            return Ok(productAreas.OrderBy(i => i.Text));
        }

        [Route("api/getChannelPartnerList")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetChanelPartnerList(string location, string productArea)
        {
            var channelPartners = _findHelper.GetChannelPartners(location, productArea);

            var partnerLocations = channelPartners.Select(x => x.Location).Distinct();

            var locationList = DataHelpers.GetCountrySelectItems().Where(x => partnerLocations.Contains(x.Value));

            var urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();

            ChannelPartnerModel response = new ChannelPartnerModel
            {
                ChannelPartnerList = new List<ChannelPartnerItem>(),
                LocationList = new List<DropDownModel>()
            };

            //Prepare channel partner list
            foreach (var partner in channelPartners)
            {
                var channelPartner = new ChannelPartnerItem
                {
                    Location = partner.Location,
                    Products = string.Join(", ", partner.ProductAreaStringList),
                    Name = partner.ChannelPartnerName
                };

                if (partner.Website != null)
                {
                    channelPartner.Url = partner.Website.ToString();
                }
                else if (partner.ContactEmail != null)
                {
                    channelPartner.Url = "mailto:" + partner.ContactEmail;
                }

                response.ChannelPartnerList.Add(channelPartner);
            }

            //Prepare channel partner location list
            foreach (var item in locationList)
            {
                response.LocationList.Add(new DropDownModel
                {
                    Text = item.Text,
                    Value = item.Value.ToString()
                });
            }

            return Ok(response);
        }

        #endregion

        /// <summary>
        /// Get the newest events based on the event start time
        /// </summary>
        [Route("api/getLatestEvents")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetLatestEvents(string lang = "", int size = 4)
        {
            var cacheKey = $"ContentListingApiController.GetLatestEvents_SiteSettings:{_settingRepository.SiteSettings?.ContentLink.ID}_language:{lang}_size:{size}";

            ListWithPagingModel<EventModel> apiPageModel;

            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<EventModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);

                // Set culture of current thread
                try
                {
                    _contentLanguageAccessor.SetPreferredCulture(lang);
                }
                catch (Exception)
                {
                    // Do nothing as this block is used to prevent exception.
                }

                // Execute Find lookup.
                var findResult = _findHelper.GetLatestEvents(languageInfo, size);

                // Construct model base on return list
                apiPageModel = findResult.ToApiModel(e =>
                {
                    var detailItem = ModelConversionHelper.ConvertEventPageForWebApi(e);
                    if (!e.TryGetValidTagPage(out _))
                    {
                        detailItem.WebinarText = null;
                        detailItem.IsHideContentTypeTag = true;
                    }
                    return detailItem;
                });

                // Set the status of request
                apiPageModel.Result = true;

                // Insert value back to the cache with LastestEvents cache rule
                _websiteCache.Insert(cacheKey, apiPageModel, "LastestEvents");
            }

            return Ok(apiPageModel);
        }

        /// <summary>
        /// Get the newest events based on the event start time
        /// </summary>
        [Route("api/getAllMarkets")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetAllMarkets(string lang = "", string host = "")
        {
            // This call depends on siteSettings (there could be multiple sites - ex Canadian site), so we need to take account of site settings in to cache key.
            var cacheKey = $"ContentListingApiController.GetAllMarkets_SiteSettings:{_settingRepository.SiteSettings?.ContentLink.ID}_language:{lang}_host:{Request.GetAuthorityPart()}";

            if (_websiteCache.TryGet(cacheKey, out List<MarketItemModel> allMarkets))
            {
                return Ok(allMarkets);
            }

            // Set culture of current thread
            try
            {
                _contentLanguageAccessor.SetPreferredCulture(lang);
            }
            catch (Exception)
            {
                // Do nothing as this block is used to prevent exception.
            }

            // Execute Find lookup.
            var findResult = _findHelper.GetAllMarkets();

            var allLocationPages = new List<PageData>();

            // Construct model base on return list
            allMarkets = findResult.Select(t =>
            {
                var marketItemModel = new MarketItemModel
                {
                    MarketName = t.MarketName,
                    MarketIdentifier = t.MarketIdentifier,
                    Id = t.ContentLink.ID.ToString(),
                    IsGlobalMarket =
                        t.ContentLink.CompareToIgnoreWorkID(_settingRepository.SiteSettings?.GlobalMarketTagPage),
                    SiteLinks = t.SiteLinks?.Select(x => new LinkItemModel
                    {
                        Text = x.Text,
                        Link = Url.ContentUrl(x.Href)
                    }).ToList(),
                };
                    
                if (_contentRepository.TryGet<PageData>(t.LocationPage, out var page))
                {
                    allLocationPages.Add(page);
                    marketItemModel.LocationLink = new LinkItemModel
                    {
                        Text = page.Name,
                        Link = ModelConversionHelper.BuildAbsoluteUrl(
                            page.GetFriendlyUrl(page.Language.Name))
                    };
                }
                return marketItemModel;
            }).ToList();

            // create descendants cache keys, when any descendants change, move, delete... this cache will be refreshed
            var rootDependencyReferences = allLocationPages.Select(s => s.ParentLink)
                .Distinct().ToList();
            rootDependencyReferences.Add(_settingRepository.SiteSettings?.MarketTagContainer);
            // Insert value back to the cache, the markets cache depend on settings page & global market tag pages.
            _websiteCache.Insert(cacheKey, allMarkets, _websiteCache.GetCacheEvictionPolicy(rootDependencyReferences,
            [
                _settingRepository.SiteSettings?.ContentLink
            ]));

            return Ok(allMarkets);
        }

        /// <summary>
        /// Gets the generic pages (public content pages). This API call is used by Generic List Page.
        /// </summary>
        /// <param name="toDate">The to date filter (publish date)</param>
        /// <param name="pageId">The current page id</param>
        /// <param name="lang">The language.</param>
        /// <param name="query">The search text</param>
        /// <param name="cats">The list of categories</param>
        /// <param name="userMarket">The user's selected globalization market</param>
        /// <param name="fromDate">The from date filter (publish date)</param>
        /// <param name="pageSize">Page size (default 12)</param>
        /// <param name="pageNum">Page number (default 1)</param>
        /// <returns></returns>
        [Route("api/getGenericPages")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetGenericPages([FromQuery] string query, string cats, string locs,
            string fromDate, string toDate, int pageId, string lang = "", int pageSize = 12, int pageNum = 1)
        {
            // Construct the cache key
            var cacheKey =
                $"GenericListingController.GetGenericPages_pageId:{pageId}_language:{lang}_pageSize:{pageSize}_pageNum:{pageNum}";
            if (!string.IsNullOrWhiteSpace(query))
            {
                cacheKey = $"{cacheKey}_query:{query}";
            }
            if (!string.IsNullOrWhiteSpace(cats))
            {
                cacheKey = $"{cacheKey}_categories:{cats}";
            }
            if (!string.IsNullOrWhiteSpace(locs))
            {
                cacheKey = $"{cacheKey}_market:{locs}";
            }
            if (!string.IsNullOrWhiteSpace(fromDate))
            {
                cacheKey = $"{cacheKey}_fromDate:{fromDate}";
            }
            if (!string.IsNullOrWhiteSpace(toDate))
            {
                cacheKey = $"{cacheKey}_toDate:{toDate}";
            }

            ListWithPagingModel<PublicContentModel> apiPageModel = null;

            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<PublicContentModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                // Set culture of current thread
                try
                {
                    _contentLanguageAccessor.SetPreferredCulture(lang);
                }
                catch (Exception)
                {
                    // Do nothing as this block is used to prevent exception.
                }

                var genericListPage = _contentRepository.Get<IContent>(new ContentReference(pageId)) as GenericListPage;

                if (genericListPage != null)
                {
                    // Prepare parameters to send to Find helper
                    var categoryTagIds = cats.ParseIdList().Where(i => i > 0).ToList();
                    var marketIds = locs.ParseIdList().Where(i => i > 0).ToList();

                    // Parse datetime strings
                    var fromDateParam = StringHelpers.ParseDateTime(fromDate, Core.Global.DateTimeFormats.DateFilterFormat);
                    var toDateParam = StringHelpers.ParseDateTime(toDate, Core.Global.DateTimeFormats.DateFilterFormat);

                    // Correct the range of From Date & To Date (From Date must be exactly the beginning of the day & To Date must be 1 second before the start of new day)
                    fromDateParam = fromDateParam?.Date;
                    toDateParam = toDateParam?.AddDays(1).Date;

                    var result = _findHelper.GetGenericPages(-1, genericListPage.ContentTypeTags?.Select(t => t.ID).ToList(), categoryTagIds, marketIds,
                        null, query, genericListPage.Language, pageSize, pageNum, fromDateParam, toDateParam);

                    apiPageModel = result.ToApiModel(x => ModelConversionHelper.ConvertPublicContentPageForWebApi(x));
                    apiPageModel.Result = true;

                    // Insert value back to the cache with default expiry (on master cache key)
                    _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
                }
            }

            if (apiPageModel != null)
                return Ok(apiPageModel);

            apiPageModel = new ListWithPagingModel<PublicContentModel>
            {
                Result = false,
                ErrorMessage =
                    string.Format(LocalizationService.Current.GetString("/apimessages/genericlistpagefailed"),
                        pageId)
            };

            return Ok(apiPageModel);
        }

        /// <summary>
        /// Get past & upcoming event for event block.
        /// </summary>
        /// <param name="lang">The language.</param>
        /// <param name="blockId">The block identifier (content reference Id).</param>
        /// <returns></returns>
        [Route("api/getUpcomingEvents")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetUpcomingEvents([FromQuery] string lang, [FromQuery] int blockId)
        {
            var eventBlock = _contentRepository.Get<IContent>(new ContentReference(blockId)) as EventBlock;

            // NOTE: not count on the currentTypeId in cache key since a content has always its contentTypeId
            var cacheKey =
                $"ContentListingApiController.GetUpcomingEvents_language:{lang}_blockId:{blockId}";

            ListWithPagingModel<EventModel> apiPageModel = null;
            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<EventModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);

                // Set culture of current thread
                try
                {
                    if (languageInfo != null)
                    {
                        Thread.CurrentThread.CurrentUICulture = languageInfo;
                    }

                    _contentLanguageAccessor.SetPreferredCulture(lang);
                }
                catch (Exception)
                {
                    // Do nothing as this block is used to prevent exception.
                }

                if (eventBlock != null)
                {
                    IEnumerable<int> categoryTagIds = (eventBlock.CategoryTags ?? new List<ContentReference>()).Select(t => t.ID);
                    IEnumerable<int> marketTagIds = (eventBlock.MarketTags ?? new List<ContentReference>()).Select(t => t.ID);
                    IEnumerable<int> internalTagIds = (eventBlock.InternalTags ?? new List<ContentReference>()).Select(t => t.ID);
                    var result = new PagedResultModel<EventPage>();
                    if (eventBlock.NumberOfItems > 0)
                    {
                        // Execute Find lookup.
                        result = _findHelper.GetUpcomingEvents(languageInfo,
                            new AscendingSortedSet<int>(categoryTagIds),
                            new AscendingSortedSet<int>(marketTagIds),
                            new AscendingSortedSet<int>(internalTagIds),
                            DateTime.UtcNow, eventBlock.NumberOfItems);
                    }

                    // Construct model base on return list
                    apiPageModel = result.ToApiModel(e =>
                    {
                        var detailItem = ModelConversionHelper.ConvertEventPageForWebApi(e);
                        if (!e.TryGetValidTagPage(out _))
                        {
                            detailItem.WebinarText = null;
                            detailItem.IsHideContentTypeTag = true;
                        }
                        return detailItem;
                    });

                    // Set the status of request
                    apiPageModel.Result = true;

                    // Insert value back to the cache with event block cache rule
                    _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
                }
            }

            if (apiPageModel != null)
                return Ok(apiPageModel);

            apiPageModel = new ListWithPagingModel<EventModel>
            {
                Result = false,
                ErrorMessage =
                    string.Format(LocalizationService.Current.GetString("/apimessages/genericfeedsblockfailed"),
                        blockId)
            };

            return Ok(apiPageModel);
        }


        /// <summary>
        /// Get past & upcoming event for event block.
        /// </summary>
        /// <param name="lang">The language.</param>
        /// <param name="blockId">The block identifier (content reference Id).</param>
        /// <returns></returns>
        [Route("api/getPastEvents")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetPastEvents([FromQuery] string lang, [FromQuery] int blockId)
        {
            var eventBlock = _contentRepository.Get<IContent>(new ContentReference(blockId)) as EventBlock;

            // NOTE: not count on the currentTypeId in cache key since a content has always its contentTypeId
            var cacheKey =
                $"ContentListingApiController.GetPastEvents_language:{lang}_blockId:{blockId}";

            ListWithPagingModel<EventModel> apiPageModel = null;
            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<EventModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                var languageInfo = string.IsNullOrWhiteSpace(lang) ? null : new CultureInfo(lang);

                // Set culture of current thread
                try
                {
                    _contentLanguageAccessor.SetPreferredCulture(lang);
                }
                catch (Exception)
                {
                    // Do nothing as this block is used to prevent exception.
                }

                if (eventBlock != null)
                {

                    IEnumerable<int> categoryTagIds = (eventBlock.CategoryTags ?? new List<ContentReference>()).Select(t => t.ID);
                    IEnumerable<int> marketTagIds = (eventBlock.MarketTags ?? new List<ContentReference>()).Select(t => t.ID);
                    IEnumerable<int> internalTagIds = (eventBlock.InternalTags ?? new List<ContentReference>()).Select(t => t.ID);

                    var result = new PagedResultModel<EventPage>();
                    if (eventBlock.NumberOfItems > 0)
                    {
                        // Execute Find lookup.
                        result = _findHelper.GetPastEvents(languageInfo,
                            new AscendingSortedSet<int>(categoryTagIds),
                            new AscendingSortedSet<int>(marketTagIds),
                            new AscendingSortedSet<int>(internalTagIds),
                            DateTime.UtcNow, eventBlock.NumberOfItems);
                    }

                    // Construct model base on return list
                    apiPageModel = result.ToApiModel(e =>
                    {
                        var detailItem = ModelConversionHelper.ConvertEventPageForWebApi(e);
                        if (!e.TryGetValidTagPage(out _))
                        {
                            detailItem.WebinarText = null;
                            detailItem.IsHideContentTypeTag = true;
                        }
                        return detailItem;
                    });

                    // Set the status of request
                    apiPageModel.Result = true;

                    // Insert value back to the cache with event block cache rule
                    _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
                }
            }

            if (apiPageModel != null)
                return Ok(apiPageModel);

            apiPageModel = new ListWithPagingModel<EventModel>
            {
                Result = false,
                ErrorMessage =
                    string.Format(LocalizationService.Current.GetString("/apimessages/genericfeedsblockfailed"),
                        blockId)
            };

            return Ok(apiPageModel);
        }
        
         private List<RelatedContentDetailResponse> MapRelatedToResponse(IEnumerable<RelatedContentDetail> relatedContentDetails, bool showWatermarkIcon = false)
        {
            var settingsPage = _settingRepository.SiteSettings;
            var contentTypesUsePublishedDateList = settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer ?? [];
            var results = new List<RelatedContentDetailResponse>();
            foreach (var relatedContentDetail in relatedContentDetails)
            {
                var contentPage = relatedContentDetail.ContentPage;
                var (listImageMarkup, imageAltText) = GetImageData(contentPage);

                // Populate date data
                var dateToDisplay = contentTypesUsePublishedDateList.Contains(contentPage.ContentTypeTag)
                    ? contentPage.StartPublish
                    : contentPage.Changed;

                results.Add(new RelatedContentDetailResponse()
                {
                    Id = contentPage.ContentLink.ID,
                    Score = relatedContentDetail.Score,
                    Url = contentPage.GetFriendlyUrl(),
                    Headline = contentPage.GetPageListingHeading(),
                    ListImageMarkup = listImageMarkup,
                    ImageAltText = imageAltText,
                    PublishedDateString = dateToDisplay.ToCommonDateFormatOnly()
                });
            }

            return results;
            
            // Local functions
            (string listImageMarkup, string imageAltText) GetImageData(PublicContentPage contentPage)
            {
                string listImageMarkup;
                string imageAltText;

                if (contentPage is ProductPage productPage && !string.IsNullOrWhiteSpace(productPage.Image))
                {
                    listImageMarkup =
                        ResponsiveImageHelpers.GetHtmlMarkupProductPage(productPage.Image, productPage.ImageAlt);
                    imageAltText = productPage.ImageAlt;
                }
                else
                {
                    var imageRef = contentPage.GetListingImageWithFallback();
                    listImageMarkup = ModelConversionHelper.GetResponsiveImageMarkup(imageRef, showWatermarkIcon: showWatermarkIcon);
                    imageAltText = imageRef?.AltText;
                }

                return (listImageMarkup, imageAltText);
            }
        }
        
        private bool ShouldSearchWithWordCloud(PublicContentPage publicContent, string lang,
            RelatedContentSource? relatedContentSource)
        {
            return !string.IsNullOrWhiteSpace(publicContent.MetaKeywordWordCloud)
                   &&  lang.Equals(Global.SiteMasterLanguage, StringComparison.OrdinalIgnoreCase) &&
                   relatedContentSource is RelatedContentSource.WordCloud;
        }
        
        private async Task<ListWithPagingModel<RelatedContentDetailResponse>?> GetRelatedContentByWordCloud(PublicContentPage publicContent, CultureInfo language,
            RelatedContentSource? relatedContentSource, bool showWatermarkIcon)
        {
            if (!ShouldSearchWithWordCloud(publicContent, language.Name, relatedContentSource))
            {
                return null;
            }
            
            var findResults = await _findHelper.GetRelatedContentByWordCloud(publicContent.ContentLink.ID,
                publicContent.MetaKeywordWordCloud, language);

            var apiResult = new ListWithPagingModel<RelatedContentDetailResponse>()
            {
                Data = MapRelatedToResponse(findResults.Items, showWatermarkIcon),
                PageNum = findResults.PageNumber,
                PageSize = findResults.PageSize,
                QuerySourceType = findResults.QuerySourceType,
                TotalMilliseconds = findResults.QueryTime,
                Result = true,
                Total = findResults.Total,
            };

            return apiResult;

        }
    }
}