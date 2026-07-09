using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Application.Contracts.ContentRecommendation;
using Ericsson.Core;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
namespace Ericsson.Application.ContentRecommendation
{
    public class ContentRecommendationService : IContentRecommendationService
    {
        private readonly ISettingRepository _settingRepository;
        private readonly IClient _client;
        private readonly IUrlResolver _urlResolver;
        private readonly IWebsiteCache _cache;

        private const int MinimumPagesForRecommendation = 3;
        private const int MaxTags = 3;
        private const int MaxResults = 10;

        private readonly int _numberOfVisitWeightage;
        private readonly int _timeSpentWeightage;
        private readonly int _scrollPercentageWeightage;
        private readonly long _weightScore;
        public ContentRecommendationService(ISettingRepository settingRepository,
            IClient client,
            IUrlResolver urlResolver,
            ICachingProviderFactory cacheProviderFactory)
        {
            _settingRepository = settingRepository;
            _client = client;
            _urlResolver = urlResolver;
            _cache = cacheProviderFactory.Create();
            _numberOfVisitWeightage = settingRepository.SiteSettings.NumberOfVisitWeightage;
            _timeSpentWeightage = settingRepository.SiteSettings.TimeSpentWeightage;
            _scrollPercentageWeightage = settingRepository.SiteSettings.ScrollPercentageWeightage;
            _weightScore = settingRepository.SiteSettings.NumberOfVisit * settingRepository.SiteSettings.NumberOfVisitWeightage +
                           settingRepository.SiteSettings.TimeSpent * settingRepository.SiteSettings.TimeSpentWeightage +
                           settingRepository.SiteSettings.ScrollPercentage * settingRepository.SiteSettings.ScrollPercentageWeightage;
        }

        /// <summary>
        /// Returns recommendation data from the most occurence category tag in users' browsing history
        /// </summary>
        /// <param name="pageTrackingDataList"></param>
        /// <param name="currentContentId"></param>
        /// <returns></returns>
        public async Task<List<RecommendationData>> GetPageRecommendations(List<PageTrackingData> pageTrackingDataList, int currentContentId)
        {
            if (pageTrackingDataList.Count == 0)
            {
                return [];
            }
            var topVisitedPages = pageTrackingDataList.Where(IsTopVisitedPage).ToList();
            if (topVisitedPages.Count < MinimumPagesForRecommendation)
            {
                return [];
            }
            var topTags = topVisitedPages
                .SelectMany(page => page.ContentTags)
                .GroupBy(tag => tag)
                .Select(groups => new
                {
                    Tag = groups.Key,
                    Count = groups.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(MaxTags)
                .Select(x => x.Tag)
                .ToList();
            return await GetRecommendationsByTags(topTags, currentContentId);
        }

        /// <summary>
        /// Check if the page is a top visited page based on weightage score setup in site settings
        /// </summary>
        /// <param name="trackingData"></param>
        /// <returns>Boolean</returns>
        private bool IsTopVisitedPage(PageTrackingData trackingData)
        {
            return trackingData.NumberOfVisits * _numberOfVisitWeightage +
                   trackingData.TimeSpentSeconds * _timeSpentWeightage +
                   trackingData.ScrollPercentage * _scrollPercentageWeightage
                   >= _weightScore;
        }

        /// <summary>
        /// Get related data from category tag using find
        /// </summary>
        /// <param name="tags"></param>
        /// <param name="currentContentId"></param>
        /// <returns></returns>
        private async Task<List<RecommendationData>> GetRecommendationsByTags(ICollection<int> tags, int currentContentId)
        {
            // order tag to prevent missing cache keys
            var orderedTags = tags.OrderBy(tag => tag);
            var cacheKey = $"recommendation_{string.Join("_", orderedTags)}_{currentContentId}";
            IContentResult<PublicContentPage> findResults;

            if (_cache.TryGet<IContentResult<PublicContentPage>>(cacheKey, out var cachedResults) && cachedResults.Items.Any())
            {
                findResults = cachedResults;
            }
            else
            {
                var includeContentTypes = GetRecommendContentTypes();
                var query = _client
                    .Search<PublicContentPage>()
                    .ApplyCommonFilter()
                    .FilterForVisitor()
                    .FilterCategoryTags(tags)
                    .FilterContentTypes(includeContentTypes)
                    .AddCurrentSiteFilter()
                    .SortbyPublishPage();

                if (currentContentId > 0)
                {
                    query = query.Filter(page => !page.ContentLink.ID.Match(currentContentId));
                }

                findResults = await query.Take(MaxResults).GetContentResultAsync();
                // Add data to the website cache
                _cache.Insert(cacheKey, findResults, _cache.GetCacheEvictionPolicy());
            }

            // Get random 2 results from find results to show in UI to prevent show same recommendation result to current user
            var randomTwoResults = GetRandomTwoResults(findResults);
            // Transform search results into a lightweight recommendation model
            // to avoid leaking CMS-specific types to the presentation layer.
            return randomTwoResults.Select(contentPage => new RecommendationData()
            {
                ContentId = contentPage.ContentLink.ID,
                Title = contentPage.GetPageListingHeading(),
                Url = _urlResolver.GetUrl(contentPage.ContentLink, contentPage.Language.Name, new UrlResolverArguments
                {
                    ContextMode = ContextMode.Default
                }),
                Description = CreateDescription(contentPage),
                ImageMarkup = CreateImageMarkup(contentPage)
            }).ToList();
        }

        private int[] GetRecommendContentTypes()
        {
            var contentTypeSettings = _settingRepository.SiteSettings.RecommendContentTypes;
            if (contentTypeSettings == null || contentTypeSettings.Count == 0)
            {
                return [];
            }
            return contentTypeSettings.Select(prop => prop.SelectedContentType).Distinct().ToArray();
        }

        private static string GetResponsiveImageMarkup(ExtendedImageReference imageLink)
        {
            var responsiveImageData = imageLink.ContentLink.GetResponsiveImageData(Global.ResponsiveImageTypes.ListPage, null, null, imageLink.AltText, null);
            if (responsiveImageData == null) return string.Empty;
            responsiveImageData.Path = responsiveImageData.Path.BuildAbsoluteUrl() ?? string.Empty;
            return responsiveImageData.GetHtmlMarkup(false);
        }

        /// <summary>
        /// Create recommendation content's description from preamble or meta description
        /// </summary>
        /// <param name="publicContentPage"></param>
        /// <returns>string</returns>
        private static string CreateDescription(PublicContentPage publicContentPage)
        {
            string preamble;
            // Handle news item page, press release page & article page. These page types has preambleHtml property.
            if (publicContentPage is NewsItemBasePage newsItemBasePage)
            {
                preamble = newsItemBasePage.PreambleHtml is {IsEmpty: false}
                    ? newsItemBasePage.PreambleHtml.ToString()
                    : string.Empty;
            }
            else
            {
                preamble = publicContentPage.Preamble;
            }
            return !string.IsNullOrEmpty(preamble)
                ? StringHelpers.StripHTML(preamble)
                : StringHelpers.StripHTML(publicContentPage.MetaDescription);
        }

        private static string CreateImageMarkup(PublicContentPage publicContentPage)
        {
            if (publicContentPage is ProductPage productPage && !string.IsNullOrEmpty(productPage.Image))
            {
                return ResponsiveImageHelpers.GetHtmlMarkupProductPage(productPage.Image, productPage.ImageAlt);
            }
            // Get page's image markup
            var imageRef = publicContentPage.GetListingImageWithFallback();
            return imageRef != null
                ? GetResponsiveImageMarkup(imageRef)
                : string.Empty;
        }

        /// <summary>
        /// Get random two results from find results to show on UI
        /// </summary>
        /// <param name="findResults"></param>
        /// <returns></returns>
        private static IEnumerable<PublicContentPage> GetRandomTwoResults(IContentResult<PublicContentPage> findResults)
        {
            var items = findResults.Items.ToList();
            var count = findResults.Items.Count();

            if (count <= 2)
            {
                return items;
            }

            int i1 = Random.Shared.Next(count);
            int i2;

            do
            {
                i2 = Random.Shared.Next(count);
            } while (i2 == i1);

            var randomTwo = new[]
            {
                items[i1],
                items[i2]
            };
            return randomTwo;
        }
    }
}