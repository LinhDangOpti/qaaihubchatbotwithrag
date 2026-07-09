using EPiServer;
using EPiServer.Core;
using EPiServer.Filters;
using EPiServer.Security;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Caching;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Business
{
    public class ContentLocator
    {
        private readonly IContentRepository _contentRepository;
        private readonly IContentProviderManager _providerManager;
        private readonly IPageCriteriaQueryService _pageCriteriaQueryService;
        private readonly IWebsiteCache _websiteCache;

        public ContentLocator()
        {
        }

        public ContentLocator(IContentRepository contentRepository,
            IContentProviderManager providerManager,
            IPageCriteriaQueryService pageCriteriaQueryService,
            ICachingProviderFactory cachingProviderFactory)
        {
            _contentRepository = contentRepository;
            _providerManager = providerManager;
            _pageCriteriaQueryService = pageCriteriaQueryService;
            _websiteCache = cachingProviderFactory.Create();
        }

        public virtual IEnumerable<T> GetAll<T>(ContentReference rootLink)
            where T : PageData
        {
            var children = _contentRepository.GetChildren<PageData>(rootLink);
            foreach (var child in children)
            {
                if (child is T childOfRequestedTyped)
                {
                    yield return childOfRequestedTyped;
                }

                foreach (var descendant in GetAll<T>(child.ContentLink))
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>
        /// Returns pages of a specific page type
        /// </summary>
        /// <param name="pageLink"></param>
        /// <param name="recursive"></param>
        /// <param name="pageTypeId">ID of the page type to filter by</param>
        /// <returns></returns>
        public IEnumerable<PageData> FindPagesByPageType(PageReference pageLink, bool recursive, int pageTypeId)
        {
            if (ContentReference.IsNullOrEmpty(pageLink))
            {
                throw new ArgumentNullException(nameof(pageLink), "No page link specified, unable to find pages");
            }

            var pages = recursive
                ? FindPagesByPageTypeRecursively(pageLink, pageTypeId)
                : _contentRepository.GetChildren<PageData>(pageLink);

            return pages;
        }

        // Type specified through page type ID
        private IEnumerable<PageData> FindPagesByPageTypeRecursively(PageReference pageLink, int pageTypeId)
        {
            var criteria = new PropertyCriteriaCollection
            {
                new PropertyCriteria
                {
                    Name = "PageTypeID",
                    Type = PropertyDataType.PageType,
                    Condition = CompareCondition.Equal,
                    Value = pageTypeId.ToString(CultureInfo.InvariantCulture)
                }
            };

            // Include content providers serving content beneath the page link specified for the search
            if (_providerManager.ProviderMap.CustomProvidersExist)
            {
                var contentProvider = _providerManager.ProviderMap.GetProvider(pageLink);

                if (contentProvider.HasCapability(ContentProviderCapabilities.Search))
                {
                    criteria.Add(new PropertyCriteria
                    {
                        Name = "EPI:MultipleSearch",
                        Value = contentProvider.ProviderKey
                    });
                }
            }

            return _pageCriteriaQueryService.FindPagesWithCriteria(pageLink, criteria);
        }

        public IEnumerable<T> GetChildren<T>(ContentReference rootReference) where T : SitePageData
        {
            var pages = _contentRepository.GetChildren<T>(rootReference, LanguageSelector.AutoDetect()).ToList();
            return FilterForVisitor.Filter(pages).Cast<T>().ToList();
        }

        public IEnumerable<T> GetDescendentPages<T>(ContentReference root, CultureInfo language,
            bool onlyPublished = true, bool fallbackToMaster = false) where T : SitePageData
        {
            // Get the name of the language branch.
            var languageName = language.Name;

            // Create a cache key
            var cacheKey = $"GetDescendentPages_{typeof(T)}_{root.ID}_{languageName}_{onlyPublished}";

            if (!_websiteCache.TryGet(cacheKey, out List<T> pages))
            {
                // Get all pages that exists in the specified tree with correct language and is of the specified type.
                var descendants = _contentRepository.GetDescendents(root).Where(r => r is PageReference).ToList();
                var pageDataObjects = !fallbackToMaster
                    ? _contentRepository.GetItems(descendants, language).Cast<PageData>()
                    : _contentRepository.GetItems(descendants,
                        new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster(language))).Cast<PageData>();
                pageDataObjects = pageDataObjects.Where(p => p is T);

                if (onlyPublished)
                {
                    var collection = pageDataObjects.Cast<IContent>().ToList();
                    new FilterPublished(PagePublishedStatus.Published).Filter(collection);
                    pageDataObjects = collection.AsEnumerable().Cast<T>();
                }

                pages = pageDataObjects.Cast<T>().ToList();

                if (pages.Any())
                {
                    _websiteCache.Insert(cacheKey, pages, _websiteCache.GetCacheEvictionPolicy());
                }
            }

            // Read access filter must be done after the cache, because it is depend on the specific user.
            if (onlyPublished)
            {
                var readAccessCollection = pages.Cast<IContent>().ToList();
                new FilterAccess(AccessLevel.Read).Filter(readAccessCollection);
                var readablePages = readAccessCollection.AsEnumerable().Cast<T>();
                return readablePages;
            }

            return pages;
        }

        public IEnumerable<T> GetPages<T>(IEnumerable<ContentReference> items) where T : SitePageData
        {
            var contentReferences = items.ToList();

            var validContentRefs =
                contentReferences.Where(c => !ContentReference.IsNullOrEmpty(c))
                    .ToList();

            var pages = _contentRepository.GetItems(validContentRefs,
                    new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())).Where(p => p is T).Cast<T>()
                .ToList();

            return FilterForVisitor.Filter(pages).Cast<T>().ToList();
        }

        public virtual T GetContentData<T>(ContentReference contentLink, CultureInfo language = null) where T : ContentData
        {
            T content;

            if (ContentReference.IsNullOrEmpty(contentLink))
                return null;

            if (language == null)
                _contentRepository.TryGetPublishedContent(contentLink, out content);
            else
                _contentRepository.TryGetPublishedContent(contentLink, language, out content);

            return content;
        }

        public bool QueryDistinctAccess(IContent content, AccessLevel requestedLevel)
        {
            return content.QueryDistinctAccess(requestedLevel);
        }

        public ContentReference ParseContentReference(string contentId)
        {
            return ContentReference.Parse(contentId);
        }

        /// <summary>
        /// Get content which is the nearest ancestor for given ContentReference
        /// </summary>
        public T GetNearestAncestor<T>(ContentReference contentLink)
        {
            var ancestor = _contentRepository.GetAncestors(contentLink).FirstOrDefault(c => c is T);
            return (T)ancestor;
        }

        /// <summary>
        /// Get (recursively) content which is the nearest ancestor for given Page data
        /// </summary>
        /// <remarks>Recursively to the StartPage only</remarks>
        public virtual T GetNearestAncestorPage<T>(PageData currentPage) where T : PageData
        {
            if (!_contentRepository.TryGet(currentPage.ParentLink, out PageData parent))
                return null;

            return parent is T pageData ? pageData : parent is StartPage ? null : GetNearestAncestorPage<T>(parent);
        }
        
        /// <summary>
        /// Default CreateWritableClone is not virtual, so we need to wrap it here to be able to mock it in tests
        /// </summary>
        /// <param name="original"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public virtual T CreateWritableClone<T>(T original) where T : PageData
        {
            return (T)original.CreateWritableClone();
        }
    }
}