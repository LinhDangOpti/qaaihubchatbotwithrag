using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Cms;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Entities;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations.Caching
{
    /// <summary>
    /// Helpers class for Akamai CDN related events when content change occurred.
    /// </summary>
    public class CdnCacheHelpers : ICdnCacheHelpers
    {
        /// <summary>
        /// The content loader
        /// </summary>
        private readonly IContentLoader _contentLoader;

        private readonly ISettingRepository _settingRepository;

        private readonly ICacheToBePurgedService _cacheToBePurgedService;

        private readonly IWebsiteLogger _websiteLogger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CdnCacheHelpers"/> class.
        /// </summary>
        /// <param name="websiteLogger">The logger.</param>
        /// <param name="contentLoader">The content loader.</param>
        /// <param name="settingRepository">The setting repository.</param>
        /// <param name="cacheToBePurgedService">The service to insert cache purge entry to DB table.</param>
        public CdnCacheHelpers(
            IContentLoader contentLoader,
            ISettingRepository settingRepository,
            IWebsiteLogger websiteLogger,
            ICacheToBePurgedService cacheToBePurgedService)
        {
            _contentLoader = contentLoader;
            _settingRepository = settingRepository;
            _cacheToBePurgedService = cacheToBePurgedService;
            _websiteLogger = websiteLogger;
        }

        public async Task AddToPurgingQueueAsync(IContent content, ContentEventArgs e = null)
        {
            if (content is PageData page)
                await AddToPurgingQueueAsync(page, e);

            // If published content is a block, find all pages which reference the block & purge them from Akamai cache.
            if (content is BlockData blockData)
                await AddToPurgingQueueAsync(blockData);

            if (content is MediaData media)
                await AddToPurgingQueueAsync(media);
        }

        /// <summary>
        /// Purges the Akamai cache for a specified public content page.
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="e">The content event args.</param>
        public async Task AddToPurgingQueueAsync(PageData page, ContentEventArgs e)
        {
            // Detect if the save action is performed by schedule jobs for patching data, in this case we won't purge akamai cache as it may flooding the CPU
            var currentPrincipal = PrincipalInfo.CurrentPrincipal;
            if (string.Equals(currentPrincipal.Identity.Name, Global.Principals.ServiceAccount, StringComparison.InvariantCultureIgnoreCase))
            {
                return;
            }

            // If page is product page, we need to purge Akamai cache for its ancestors as well.
            if (page is ProductPage productPage)
            {
                var allPages = _contentLoader.GetAncestors(productPage.ContentLink).Where(t => t is ProductPage).Cast<PageData>().ToList();
                allPages.Add(productPage);
                await AddToPurgingQueueAsync(allPages, e);
                return;
            }

            await AddToPurgingQueueAsync(new List<PageData> { page }, e);
        }

        /// <summary>
        /// Purges the Akamai cache for the specified block (all public content pages which reference the block).
        /// </summary>
        /// <param name="block">The block.</param>
        public async Task AddToPurgingQueueAsync(BlockData block)
        {
            await SaveCachePurgeEntriesForBlock(block);
        }

        /// <summary>
        /// Purges the Akamai cache for the specified media data.
        /// </summary>
        /// <param name="mediaData">The media data</param>
        public async Task AddToPurgingQueueAsync(MediaData mediaData)
        {
            // Need to generate friendly url before queuing background task,
            // otherwise if this is a moving to trash or delete event, we won't be able to get the url in background task
            var purgeUrls = mediaData?.GetCdnPurgeUrls();
            if (purgeUrls == null || !purgeUrls.Any())
            {
                return;
            }

            await SaveCachePurgeEntriesForMedia(purgeUrls);
        }

        /// <summary>
        /// Purges the akamai cache for a list of pages corresponding with the content event args.
        /// </summary>
        /// <param name="pages">The pages.</param>
        public async Task AddToPurgingQueueAsync(List<PageData> pages, ContentEventArgs e = null)
        {
            // Need to generate friendly url before queuing background task if this is a moving or delete event
            var isMovedOrDeletedEvent = e is MoveContentEventArgs || e is DeleteContentEventArgs;
            var cacheToBePurgeds = new List<CacheToBePurgedAddModel>();
            var urlToBePurgeds = new string[] { };

            if (isMovedOrDeletedEvent)
            {
                // Everything in the background task block is executed later when the content is already moved or deleted
                // so we need to calculate the cache tag before entering background task.
                urlToBePurgeds = pages
                    .SelectMany(t => t.GetCdnPurgeUrls())
                    .Where(url => !string.IsNullOrWhiteSpace(url))
                    .Distinct()
                    .ToArray();

                cacheToBePurgeds.AddRange(urlToBePurgeds.Select(url => new CacheToBePurgedAddModel { ContentUrl = url }));

                try
                {
                    await _cacheToBePurgedService.AddAsync(cacheToBePurgeds);
                }
                catch (Exception ex)
                {
                    _websiteLogger.Error(ex, "Can not save new CacheToBePurged to db");
                }
            }
            else
            {
                await SaveCachePurgeEntries(pages);
            }
        }

        public async Task SaveCachePurgeEntries(List<PageData> pages)
        {
            var cacheToBePurgeds = new List<CacheToBePurgedAddModel>();
            cacheToBePurgeds.AddRange(pages.Select(page => new CacheToBePurgedAddModel
            {
                ContentId = page.ContentLink.ID,
                CultureInfo = page.Language,
            }));

            try
            {
                await _cacheToBePurgedService.AddAsync(cacheToBePurgeds);
            }
            catch (Exception ex)
            {
                _websiteLogger.Error(ex, "Can not save new CacheToBePurged to db");
            }
        }

        public async Task SaveCachePurgeEntriesForMedia(List<string> purgeUrls)
        {
            try
            {
                await _cacheToBePurgedService.AddAsync(purgeUrls.Select(t => new CacheToBePurgedAddModel
                {
                    ContentUrl = t
                }));
            }
            catch (Exception ex)
            {
                _websiteLogger.Error(ex, "Can not save new CacheToBePurged to db");
            }
        }

        public async Task SaveCachePurgeEntriesForBlock(BlockData block)
        {
            var referencedPages = new List<PageData>();
            GetPageReferences((block as IContent)?.ContentLink, ref referencedPages);
            if (referencedPages.Any())
            {
                await AddToPurgingQueueAsync(referencedPages);
            }
        }

        /// <summary>
        /// Calculates the akamai cache tags need to be purged when specified contents change occur.
        /// </summary>
        /// <param name="pages">All of the pages associated with this content changes.</param>
        private HashSet<string> CalculateAkamaiCacheTagsByContentChange(List<PageData> pages)
        {
            var edgeTag = new HashSet<string>();
            // If site settings page changed, burst all api cache.
            if (pages.Any(t => t is SiteSettingsPage))
            {
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.MarketsApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.FooterApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.HeaderApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.GenericContentsApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedContentsApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.NewsPagesApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedTagContentsApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.ListablePagesApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.BlogPostsApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.AuthorRelatedContentsApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedBlogPostsApi));
                edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.LatestEventsApi));
            }
            else
            {
                // Check if the pages changed should cause markets api change
                if (pages.Any(t => t is MarketTagPage))
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.MarketsApi));

                // Check if pages changed should cause main menu API change
                var firstPage = pages.FirstOrDefault();
                var siteSettings = firstPage != null ? _settingRepository.GetSiteSettingsForContent(firstPage.ContentLink) : null;
                var ancestors = pages.SelectMany(t => t.Ancestors()).Distinct().ToList();

                // Any pages changed under mega menu container should burst mega menu API cache
                if (!ContentReference.IsNullOrEmpty(siteSettings?.MegaMenuContainer))
                {
                    if (ancestors.Contains(siteSettings?.MegaMenuContainer.ID.ToString()))
                        edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.HeaderApi));
                }

                // Burst other API cache
                if (pages.Any(t => t is PublicContentPage))
                {
                    if (!edgeTag.Contains(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.HeaderApi)))
                    {
                        edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.HeaderApi));
                    }

                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.FooterApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.GenericContentsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedContentsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.NewsPagesApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedTagContentsApi));
                }

                if (pages.Any(t => t is ListablePage))
                {
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.ListablePagesApi));
                }

                if (pages.Any(t => t is BlogPostPage) || pages.Any(t => t is ContributorPage) || pages.Any(t => t is ArticlePage))
                {
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.BlogPostsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.AuthorRelatedContentsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedBlogPostsApi));
                }

                if (pages.Any(t => t is EventPage))
                {
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.LatestEventsApi));
                }

                // For tag page, pretty much all API need to be bursted
                if (pages.Any(t => t is TagPage))
                {
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.ListablePagesApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.GenericContentsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedContentsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.NewsPagesApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedTagContentsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.BlogPostsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.AuthorRelatedContentsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.RelatedBlogPostsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.LatestEventsApi));
                    edgeTag.Add(StringHelpers.GetActualEdgeCacheTagHeader(Global.EdgeCacheTags.CategoriesApi));
                }
            }

            return edgeTag;
        }

        /// <summary>
        /// Gets the all pages which reference to a block (including owner page of block inside content asset folder).
        /// </summary>
        /// <param name="blockReference">The block reference.</param>
        /// <param name="referencedPages">The referenced pages.</param>
        private void GetPageReferences(ContentReference blockReference, ref List<PageData> referencedPages)
        {
            var contentRepo = ServiceLocator.Current.GetInstance<IContentRepository>();
            var referenceToBlocks = contentRepo.GetReferencesToContent(blockReference, false).ToList();
            if (referenceToBlocks.Any())
            {
                foreach (var reference in referenceToBlocks)
                {
                    if (contentRepo.TryGet<IContent>(reference.OwnerID,
                        new LoaderOptions().Add(LanguageLoaderOption.Specific(reference.OwnerLanguage)),
                        out var targetContent))
                    {
                        if (targetContent is SiteSettingsPage settingsPage)
                        {
                            referencedPages.Add(settingsPage);
                        }
                        else if (targetContent is PublicContentPage publicContentPage)
                        {
                            referencedPages.Add(publicContentPage);
                        }
                        else if (targetContent is BlockData blockData)
                        {
                            // If the reference content is a block, trigger recursive call to purge all public content pages which reference this block
                            GetPageReferences((blockData as IContent).ContentLink, ref referencedPages);
                        }
                    }
                }
            }
            else
            {
                // If block doesn't have any reference, it could be inside a page or block's asset folder.
                var contentAssetHelper = ServiceLocator.Current.GetInstance<ContentAssetHelper>();
                var assetOwner = contentAssetHelper.GetAssetOwner(blockReference);
                if (assetOwner != null)
                {
                    if (assetOwner is PublicContentPage publicContentPage)
                    {
                        referencedPages.Add(publicContentPage);
                    }

                    if (assetOwner is BlockData blockData)
                    {
                        GetPageReferences((blockData as IContent).ContentLink, ref referencedPages);
                    }
                }
            }
        }
    }
}
