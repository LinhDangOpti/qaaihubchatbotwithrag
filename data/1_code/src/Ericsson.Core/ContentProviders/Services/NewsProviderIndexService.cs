using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Framework.Cache;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.ContentProviders.Models.Enum;
using Ericsson.Core.ContentProviders.Provider;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Services
{
    /// <summary>
    /// Handle index content of provider
    /// </summary>
    //[ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient)]
    public class NewsProviderIndexService
    {
        private readonly IObjectInstanceCache _objectInstanceCache;
        private readonly IWebsiteLogger _logger;
        private readonly IClient _client;
        private readonly IContentRepository _contentRepository;
        private readonly NewsContentProvider _contentProvider;
        private readonly IContentIndexer _contentIndexer;

        private bool? _disableIndex;

        /// <summary>
        /// Check if current instance can index item or not, if instance received event from other instances, it'll not index item, otherwise
        /// </summary>
        protected bool DisableIndex
        {
            get
            {
                if (_disableIndex.HasValue)
                    return _disableIndex == true;
                // flag will be stored in memories cache
                var cacheValue = _objectInstanceCache.Get(ProviderConstant.NewsProviderDisableIndexCacheKey);
                _disableIndex = cacheValue is true;

                return _disableIndex == true;
            }
        }


        public NewsProviderIndexService(NewsContentProvider contentProvider) : this(
            ServiceLocator.Current.GetInstance<IContentRepository>(),
            ServiceLocator.Current.GetInstance<IClient>(),
            ServiceLocator.Current.GetInstance<IWebsiteLogger>(),
            ServiceLocator.Current.GetInstance<IObjectInstanceCache>(),
            ServiceLocator.Current.GetInstance<IContentIndexer>())
        {
            _contentProvider = contentProvider;
        }

        private NewsProviderIndexService(IContentRepository contentRepository,
            IClient client, IWebsiteLogger logger,
            IObjectInstanceCache objectInstanceCache,
            IContentIndexer contentIndexer)
        {
            _contentRepository = contentRepository;
            _client = client;
            _logger = logger;
            _objectInstanceCache = objectInstanceCache;
            _contentIndexer = contentIndexer;
        }

        #region Index and cache content of provider

        /// <summary>
        /// index all children of a content reference in current provider
        /// </summary>
        /// <param name="contentReference">root content reference need to index</param>
        /// <param name="removeIndex">if true, will remove all index of current node, otherwise</param>
        /// <returns></returns>
        public async Task<Result> IndexAllChildren(ContentReference contentReference, bool removeIndex)
        {
            try
            {
                if (contentReference.IsContentInNewsProvider())
                    if (DisableIndex)
                    {
                        return Result.Empty;
                    }

                if (removeIndex)
                {
                    // clear cache content of original will clear cache content of provider to make sure index get latest content
                    var removeIndexResult = await RemoveIndex(contentReference, true);
                    if (removeIndexResult.Status == IndexStatus.Fail)
                    {
                        return removeIndexResult;
                    }
                }

                var langsIndex = _contentProvider.AvailableLanguages.Select(m => new CultureInfo(m));
                _contentIndexer.IndexFrom(contentReference, true, langsIndex);
                return Result.Success;
            }
            catch (Exception e)
            {
                _logger.Error(e, "Index content error");
                return Result.Error(e.Message);
            }
        }

        /// <summary>
        /// Index special item of current provider
        /// </summary>
        /// <param name="content">indexed item</param>
        /// <param name="removeIndex">if true, will remove old index</param>
        /// <returns></returns>
        public async Task<Result> IndexSingleItem(PageData content, bool removeIndex)
        {
            try
            {
                if (!ShouldIndex(content.ContentLink))
                {
                    return Result.Empty;
                }

                if (removeIndex)
                {
                    // clear cache content of original will clear cache content of provider to make sure index get latest content
                    var removeIndexResult = await RemoveIndex(content.ContentLink, false);
                    if (removeIndexResult.Status == IndexStatus.Fail)
                    {
                        return removeIndexResult;
                    }
                }

                _contentIndexer.Index(content);
                return Result.Success;
            }
            catch (Exception e)
            {
                var message = $"Index content language for provider error {content.ContentLink.ID}";
                _logger.Error(e, message);
                return Result.Error(message);
            }
        }

        /// <summary>
        /// Index special item of current provider
        /// </summary>
        /// <param name="contentReference">content link of indexed item</param>
        /// <param name="removeIndex">if true, will remove old index</param>
        /// <returns></returns>
        public async Task<Result> IndexSingleItem(ContentReference contentReference, bool removeIndex)
        {
            try
            {
                if (!ShouldIndex(contentReference)
                    || !_contentRepository.TryGet<PageData>(contentReference, CultureInfo.InvariantCulture,
                        out var content))
                {
                    return Result.Empty;
                }

                return await IndexSingleItem(content, removeIndex);
            }
            catch (Exception e)
            {
                var message = $"Index content language for provider error {contentReference.ID}";
                _logger.Error(e, message);
                return Result.Error(message);
            }
        }

        /// <summary>
        /// Remove index of content reference in Current Provider
        /// </summary>
        /// <param name="contentReference">special provider reference to remove index</param>
        /// <param name="includeChildren">if true, remove all children's index, otherwise</param>
        /// <param name="languages">remove special language list, default remove all</param>
        /// <returns></returns>
        public Task<Result> RemoveIndex(ContentReference contentReference, bool includeChildren,
            IList<string> languages = null)
        {
            try
            {
                // check if content reference should index or not
                if (!ShouldIndex(contentReference))
                {
                    return Result.FromEmpty;
                }

                var filterBuilder = _client.BuildFilter<PageData>()
                    .And(content => content.ContentLink.ID.Match(contentReference.ID));

                // builder filter to remove all descendants index
                if (includeChildren)
                {
                    var idString = contentReference.ToReferenceWithoutVersion().ToString();
                    filterBuilder = filterBuilder.Or(c => c.Ancestors().Match(idString));
                }

                // remove index in specific languages
                if (languages?.Any() == true)
                {
                    filterBuilder.And(m => m.Language.Name.In(languages, true));
                }

                filterBuilder = filterBuilder.And(content =>
                    content.ContentLink.ProviderName.Match(_contentProvider.ProviderKey));
                var deleteResult = _client.Delete<IContent>(filterBuilder);
                return Result.FromSuccess;
            }
            catch (Exception e)
            {
                var message = $"Remove index and cache error {contentReference.ID}";
                _logger.Error(e, message);
                return Result.FromError(message);
            }
        }

        /// <summary>
        /// Remove all index of current provider
        /// </summary>
        /// <returns></returns>
        public Task<Result> RemoveAllIndexOfCurrentProvider()
        {
            try
            {
                if (DisableIndex)
                {
                    return Result.FromEmpty;
                }

                var providerKey = _contentProvider.ProviderKey;
                var deleteResult = _client.Delete<PageData>(m => m.IsContentInNewsProvider().Match(true)
                                                                 & m.ContentLink.ProviderName.Match(providerKey));
                return Result.FromSuccess;
            }
            catch (Exception e)
            {
                var message = $"Remove all index cache error {e.Message}";
                _logger.Error(e, message);
                return Result.FromError(message);
            }
        }

        /// <summary>
        /// remove then re-index all items of current provider
        /// </summary>
        /// <param name="clearAllIndex">if true, will clear old index</param>
        /// <returns></returns>
        public async Task<Result> ResetIndexOfProvider(bool clearAllIndex = true)
        {
            try
            {
                if (DisableIndex)
                {
                    return Result.Empty;
                }

                if (clearAllIndex)
                {
                    var removeIndexResult = await RemoveAllIndexOfCurrentProvider();
                    if (removeIndexResult.Status == IndexStatus.Fail)
                    {
                        return removeIndexResult;
                    }
                }

                await IndexAllChildren(_contentProvider.MappedProvider.ToFolder, false);
                return Result.Success;
            }
            catch (Exception e)
            {
                var message = $"Remove all indexs cache error {e.Message}";
                _logger.Error(e, message);
                return Result.Error(message);
            }
        }

        /// <summary>
        /// Check if current instance should index or not
        /// </summary>
        /// <param name="contentReference"></param>
        /// <returns></returns>
        private bool ShouldIndex(ContentReference contentReference)
        {
            return !DisableIndex && contentReference.IsContentInNewsProvider() ||
                   contentReference.ID == _contentProvider.EntryPoint.ID;
        }

        #endregion
    }
}