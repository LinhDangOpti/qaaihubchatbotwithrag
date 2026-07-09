#nullable enable
using System;
using System.Collections.Concurrent;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;

namespace Ericsson.Core.Helpers
{
    public static class IContentRepositoryHelper
    {
        public const int MaxNestedLevelToGetRelatedItem = 5;

        public static void GetPageReferences(this IContentRepository repository, BlockData block,
            ref List<PageData> referencedPages, int dept = 0, int maxDept = MaxNestedLevelToGetRelatedItem)
        {
            if (!(block is IContent blockContent))
            {
                return;
            }

            if (dept > maxDept)
            {
                return;
            }

            var blockLocalize = block as ILocalizable;
            List<ReferenceInformation> referenceToBlocks =
                repository.GetReferencesToContent(blockContent.ContentLink, false).ToList();

            if (referenceToBlocks.Any())
            {
                foreach (ReferenceInformation reference in referenceToBlocks)
                {
                    var blockIsMaster = blockLocalize.MasterLanguage.Equals(blockLocalize.Language);

                    // if page has the same language with block or if page and block has different language,
                    // page is considered as related when block is master and doesn't have any block language version which same as owner page version
                    if (blockLocalize.Language.Equals(reference.OwnerLanguage)
                        || (blockIsMaster && !blockLocalize.ExistingLanguages.Contains(reference.OwnerLanguage)))
                    {
                        // this case will load reference normally
                        
                        if (repository.TryGet(reference.OwnerID,
                                new LoaderOptions().Add(LanguageLoaderOption.Specific(reference.OwnerLanguage)),
                                out IContent targetContent))
                        {
                            switch (targetContent)
                            {
                                case PublicContentPage publicContentPage:
                                    referencedPages.Add(publicContentPage);
                                    break;
                                case BlockData blockData:
                                    // If the reference content is a block, trigger recursive call to purge all public content pages which reference this block
                                    repository.GetPageReferences(blockData, ref referencedPages, dept + 1, maxDept);
                                    break;
                            }
                        }
                    }

                   
                }
            }
            else
            {
                // If block doesn't have any reference, it can affect pages/blocks that load blocks inside their own asset folder.
                // But this case seems redundant.
            }
        }

        public static List<string> GetMetaLocation(this IContentRepository repository,
            ISettingRepository settingRepository, PublicContentPage page)
        {

            var locations = new List<string>();

            if (page.MarketVisible?.Any() != true)
            {
                if (repository.TryGetPublishedContent<MarketTagPage>(settingRepository.SiteSettings.GlobalMarketTagPage,
                        out var globalTagPage))
                {
                    locations.Add(globalTagPage.MarketName);
                    
                }
                return locations;
            }

            foreach (var contentReference in page.MarketVisible!)
            {
                // var marketTagPage = repository.Get<MarketTagPage>(contentReference);

                if (repository.TryGetPublishedContent<MarketTagPage>(contentReference, out var marketTagPage))
                {
                    //Add language code of child nodes. Ex: add "North America" both US and CA should be added to the tag (ignore region's language code)
                    var children = repository.GetChildren<MarketTagPage>(contentReference,
                        new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())).ToList();

                    if (children.Any())
                    {
                        foreach (var child in children)
                        {
                            if (!string.IsNullOrEmpty(child.MarketName))
                                locations.Add(child.MarketName.Trim());
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(marketTagPage.MarketName))
                            locations.Add(marketTagPage.MarketName.Trim());
                    }
                }
            }

            return locations;
        }

        /// <summary>
        /// Intercept ContentRepository.TryGet to ignore all items that haven't published any time
        /// </summary>
        /// <param name="contentLoader"></param>
        /// <param name="contentLink"></param>
        /// <param name="contentResult"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool TryGetPublishedContent<T>(this IContentLoader contentLoader,
            ContentReference contentLink, out T contentResult) where T : IContentData
        {
           
            // if content repo can't found any valid item => return false
            if (!contentLoader.TryGet(contentLink, out contentResult))
            {
                return false;
            }

            // only check publish status if content is IContent
            if (ContentIsPublished(contentResult))
            {
                return true;
            }
            contentResult = default;
            return false;

        }

        /// <summary>
        /// Intercept ContentRepository.TryGet to ignore all items that haven't published any time
        /// </summary>
        /// <param name="contentLoader"></param>
        /// <param name="contentLink"></param>
        /// <param name="settings"></param>
        /// <param name="contentResult"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool TryGetPublishedContent<T>(this IContentLoader contentLoader,
            ContentReference contentLink, LoaderOptions settings, out T contentResult) where T : IContentData
        {
            // if content repo can't found any valid item => return false
            if (!contentLoader.TryGet(contentLink, settings, out contentResult))
            {
                return false;
            }

            // only check publish status if content is IContent
            if (ContentIsPublished(contentResult))
            {
                return true;
            }
            contentResult = default;
            return false;

        }
        
        /// <summary>
        /// Intercept ContentRepository.TryGet to ignore all items that haven't published any time
        /// </summary>
        /// <param name="contentLoader"></param>
        /// <param name="contentLink"></param>
        /// <param name="cultureInfo"></param>
        /// <param name="contentResult"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool TryGetPublishedContent<T>(this IContentLoader contentLoader,
            ContentReference contentLink, CultureInfo cultureInfo, out T contentResult) where T : IContentData
        {
            // if content repo can't found any valid item => return false
            if (!contentLoader.TryGet(contentLink, cultureInfo, out contentResult))
            {
                return false;
            }

            // only check publish status if content is IContent
            if (ContentIsPublished(contentResult))
            {
                return true;
            }
            contentResult = default;
            return false;

        }
        
        /// <summary>
        /// Another version of IContentLoader.GetItems, return only published items in current context language loader
        /// due to GetItems returns items that have not been published yet
        /// </summary>
        /// <param name="contentLoader"></param>
        /// <param name="contentLinks"></param>
        /// <returns>Only Published items corresponding with content links</returns>
        public static IEnumerable<T> GetPublishedItems<T>(this IContentLoader contentLoader,
            IEnumerable<ContentReference> contentLinks) where T: IContentData
        {
            var language = CreateDefaultLoadOption();
            return contentLoader.GetPublishedItems(contentLinks, language).OfType<T>();
        }
        
        /// <summary>
        /// Override GetItems of IContentLoader to only returns Published items
        /// due to GetItems returns items that have not been published yet
        /// </summary>
        /// <param name="contentLoader"></param>
        /// <param name="contentLinks"></param>
        /// <param name="language"></param>
        /// <returns>Only Published items corresponding with content links</returns>
        public static IEnumerable<T> GetPublishedItems<T>(this IContentLoader contentLoader,
            IEnumerable<ContentReference> contentLinks,
            CultureInfo language) where T: IContentData
        {

            return contentLoader.GetItems<T>(contentLinks, language, true);

        }
        
        public static IEnumerable<IContent> GetPublishedItems(this IContentLoader contentLoader,
            IEnumerable<ContentReference> contentLinks,
            CultureInfo language) 
        {

            return contentLoader.GetItems<IContent>(contentLinks, language, true);

        }
        
        /// <summary>
        /// Override GetItems of IContentLoader to only returns Published items
        /// due to GetItems returns items that have not been published yet
        /// </summary>
        /// <param name="contentLoader"></param>
        /// <param name="contentLinks"></param>
        /// <param name="settings"></param>
        /// <returns>Only Published items corresponding with content links</returns>
        public static IEnumerable<IContent> GetPublishedItems(this IContentLoader contentLoader,
            IEnumerable<ContentReference>? contentLinks,
            LoaderOptions settings)
        {

            if (!(contentLinks ?? []).Any())
            {
                return [];
            }
            var items = contentLoader.GetItems(contentLinks, settings);

            return FilterOutUnPublishedContents(items);

        }
        
        public static IEnumerable<T> GetItems<T>(this IContentLoader contentLoader,
            IEnumerable<ContentReference>? contentLinks,
            CultureInfo language, bool onlyPublished) where T : IContentData
        {
            if (!(contentLinks ?? []).Any())
            {
                return [];
            }
            var items = contentLoader.GetItems(contentLinks, language).OfType<T>();
            if (onlyPublished)
            {
                return items;
            }

            return FilterOutUnPublishedContents(items.OfType<IContent>()).OfType<T>();

        }
        
        public static IEnumerable<IContent> GetItemsParallel(IEnumerable<ContentReference> contentLinks,
            LoaderOptions? settings = null, int maxItemsPerThread = 5000, int maximumThreads = 10,
            CancellationToken cancellationToken = default)
        {
            settings ??= CreateDefaultLoadOption();
            var items = new ConcurrentBag<IContent>();
            Parallel.ForEach(contentLinks.Chunk(maxItemsPerThread), new ParallelOptions
            {
                MaxDegreeOfParallelism = maximumThreads,
                CancellationToken = cancellationToken
            }, references =>
            {
                using var context = ServiceLocator.Current.GetInstance<IBackgroundContextFactory>().Create();
                var repo = context.Services.GetInstance<IContentRepository>();
                var itemsInChunks = repo.GetItems(references, settings);
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
                foreach (var content in itemsInChunks)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return;
                    }
                    items.Add(content);
                }
            });


            return items;
        }


        public static IEnumerable<IContent> LoadContentsOfType(this IContentRepository contentRepository,
            Type type, bool onlyGetPublishedItem = true, bool ignoreDeleteItem = true)
        {
            var contentType = InjectServicesHelper.ContentTypeRepository.Load(type);
            if (contentType == null)
            {
                return Enumerable.Empty<IContent>();
            }

            Func<IEnumerable<ContentReference>, CultureInfo, IEnumerable<IContent>> getItems;
            if (onlyGetPublishedItem)
            {
                getItems = contentRepository.GetPublishedItems;
            }
            else if (ignoreDeleteItem)
            {
                getItems = (references, lang) =>
                {
                    return contentRepository.GetItems(references, lang).Where(_ => !_.IsDeleted);
                };
            }
            else
            {
                getItems = contentRepository.GetItems;
            }
                
            var contentUsages = InjectServicesHelper.ContentUsageRepository.ListContentOfContentType(contentType);
            var results = new List<IContent>();
            foreach (var contentLinksByLang in contentUsages.GroupBy(_ => _.LanguageBranch))
            {
                var contentLinks = contentLinksByLang.Select(c => c.ContentLink)
                    .DistinctBy(_ => _.ID).Select(_ => new ContentReference(_.ID));
                var items = getItems(contentLinks, new CultureInfo(contentLinksByLang.Key));
                results.AddRange(items);
            }

            return results;
        }


        public static IEnumerable<IContent> LoadContentsOfType<TContentType>(this IContentRepository contentRepository,
            bool onlyGetPublishedItem = true)
        {
            return contentRepository.LoadContentsOfType(typeof(TContentType), onlyGetPublishedItem);
        }   

        /// <summary>
        /// filter out all unpublished items in list
        /// </summary>
        /// <param name="items">List item need to filter</param>
        /// <returns>All Published items</returns>
        private static IEnumerable<IContent> FilterOutUnPublishedContents(IEnumerable<IContent> items)
        {
            return items.Where(ContentIsPublished);
        }

        /// <summary>
        /// Check if content is Published or not
        /// </summary>
        /// <param name="contentData">content need to check</param>
        /// <typeparam name="T"></typeparam>
        /// <returns>true, if content is already published, otherwise,false</returns>
        private static bool ContentIsPublished<T>(T contentData) where T: IContentData
        {

            return contentData is IContent content && content.IsContentPublished();
        }
        
        private static LoaderOptions CreateDefaultLoadOption()
        {
            return new LoaderOptions
            {
                LanguageLoaderOption.Specific(ContentLanguage.PreferredCulture)
            };
        }
        
      
        public static bool IsInExternalReviewMode =>  InjectServicesHelper.ExternalReviewState.IsInExternalReviewContext;
    }
}