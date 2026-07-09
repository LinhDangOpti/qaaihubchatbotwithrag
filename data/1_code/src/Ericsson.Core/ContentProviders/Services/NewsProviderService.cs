using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Internal;
using EPiServer.Find.Cms;
using EPiServer.Framework.Cache;
using EPiServer.ServiceLocation;
using EPiServer.Web.Internal;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.ContentProviders.Models.Enum;
using Ericsson.Core.ContentProviders.Provider;
using Ericsson.Core.ContentProviders.Services.SettingServices;
using Ericsson.Core.ContentProviders.Services.Validations;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Services
{
    //[ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient)]
    public class NewsProviderService
    {
        private readonly IContentCacheHandler _contentCacheHandler;
        private readonly NewsProviderIndexService _providerIndexService;
        private readonly NewsContentProvider _contentProvider;
        private readonly IWebsiteLogger _logger;
        private readonly PermanentLinkMapper _permanentLinkMapper;
        private readonly INewsProviderSettingService _newsProviderSettingService;
        private readonly IObjectInstanceCache _instanceCache;
        private readonly IContentCacheKeyCreator _cacheKeyCreator;
        private readonly IContentRepository _contentRepository;

        public NewsProviderService(NewsContentProvider contentProvider)
        {
            _contentProvider = contentProvider;
            _providerIndexService = new NewsProviderIndexService(contentProvider);
            _contentCacheHandler = ServiceLocator.Current.GetInstance<IContentCacheHandler>();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _permanentLinkMapper = ServiceLocator.Current.GetInstance<PermanentLinkMapper>();
            _newsProviderSettingService = ServiceLocator.Current.GetInstance<INewsProviderSettingService>();
            _instanceCache = ServiceLocator.Current.GetInstance<IObjectInstanceCache>();
            _cacheKeyCreator = ServiceLocator.Current.GetInstance<IContentCacheKeyCreator>();
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
        }

        #region Populate cache and index
        /// <summary>
        /// Delete current provider, including index
        /// </summary>
        /// <returns></returns>
        public async Task<CreatedContentResult> ClearCurrentProvider()
        {
            await RemoveItemFromPermanentLink(_contentProvider.EntryGuid);
            _contentCacheHandler.RemoveContent(_contentProvider.MappedProvider.ToFolder);
            var indexResult = await _providerIndexService.RemoveAllIndexOfCurrentProvider();

            // delay 5s for stable content then delete content provider, make sure index remove before contents have changed
            await Task.Delay(5000);

            return new CreatedContentResult(UpdateContentStatus.Updated, indexResult);
        }

        /// <summary>
        /// re-set or create new provider
        /// </summary>
        /// <returns></returns>
        public async Task<CreatedContentResult> ResetOrCreateCurrentProvider()
        {
            _logger.Error($"NewsProvider Provider with tofolder {_contentProvider.EntryPoint.ID} request reset action");
            await RemoveCacheOfReferenceAsync(_contentProvider.EntryPoint);
            _contentProvider.ClearProviderPagesFromCache();

            var indexResult = await _providerIndexService.ResetIndexOfProvider();
            return new CreatedContentResult(UpdateContentStatus.Updated, indexResult);
        }

        /// <summary>
        /// re-set single item under provider
        /// </summary>
        /// <param name="contentReference">item link to reset</param>
        /// <param name="removeOldIndex">remove old index</param>
        /// <returns></returns>
        public async Task<CreatedContentResult> ResetSingleItem(ContentReference contentReference, bool removeOldIndex)
        {
            RemoveProviderCacheOfReference(ref contentReference);

            var indexResult = await _providerIndexService.IndexSingleItem(contentReference, removeOldIndex);
            return new CreatedContentResult(UpdateContentStatus.Updated, indexResult);
        }

        /// <summary>
        /// Remove an item from Current Provider
        /// </summary>
        /// <param name="contentReference">Content link that needs to remove</param>
        /// <param name="includeChildren">if true, will remove all descendant of current node link</param>
        /// <param name="languages">language to remove</param>
        /// <returns></returns>
        public async Task<CreatedContentResult> RemoveItem(ContentReference contentReference, bool includeChildren, IList<string> languages = null)
        {
            RemoveProviderCacheOfReference(ref contentReference);
            var indexResult = await _providerIndexService.RemoveIndex(contentReference, includeChildren, languages);
            return new CreatedContentResult(UpdateContentStatus.Updated, indexResult);
        }

        #endregion

        #region Global item change

        /// <summary>
        /// update content of current provider, if needed
        /// </summary>
        /// <param name="content">original content to update</param>
        /// <param name="oldParent">original old parent content reference</param>
        /// <returns></returns>
        public async Task<CreatedContentResult> UpdateContentOnMoved(PageData content, ContentReference oldParent)
        {
            // check if old parent is under global mapped folder or not
            var oldParentIsInProvider =
                _contentProvider.ContentUnderOriginalFolderOfProvider(oldParent, out _);
            var result = new CreatedContentResult();

            var updateContentLinkInProvider = _contentProvider.CreateProviderContentReference(content.ContentLink);
            // in case, old parent is under mapped folder, need to remove index of content
            if (oldParentIsInProvider)
            {
                _contentCacheHandler.RemoveContent(oldParent);
                var indexResult = await _providerIndexService.RemoveIndex(updateContentLinkInProvider, true, _contentProvider.AvailableLanguages);
                result.ContentStatus = UpdateContentStatus.Updated;
                result.IndexResult = indexResult;
            }

            if (!_contentProvider.ContentUnderOriginalFolderOfProvider(content))
            {
                return result;
            }
            // if content is moved to folder under mapped folder => re-calculate content
            _contentCacheHandler.RemoveContent(content.ParentLink);
            return await ResetSingleItem(updateContentLinkInProvider, false);
        }

        /// <summary>
        /// update content of current provider, if needed
        /// </summary>
        /// <param name="content">original content to update</param>
        /// <returns></returns>
        public async Task<CreatedContentResult> UpdateContentUpdated(PageData content)
        {
            if (!_contentProvider.ContentUnderOriginalFolderOfProvider(content))
            {
                return CreatedContentResult.Empty;
            }
            var parentLink = (content.ParentLink as ContentReference).CreateWritableClone();
            RemoveProviderCacheOfReference(ref parentLink, true);
            if (IsValidate(content))
            {
                return await ResetSingleItem(content.ContentLink, true);
            }
            return await RemoveItem(content.ContentLink, false);
        }

        /// <summary>
        /// clear parent cache  of current provider when mapped content create new child, if needed
        /// </summary>
        /// <param name="content">original content to update</param>
        /// <returns></returns>
        public Task<CreatedContentResult> ClearParentCacheOfCreatedContent(PageData content)
        {
            if (!_contentProvider.ContentUnderOriginalFolderOfProvider(content))
            {
                return Task.FromResult(CreatedContentResult.Empty);
            }

            var parentLink = (content.ParentLink as ContentReference).CreateWritableClone();
            RemoveProviderCacheOfReference(ref parentLink, true);
            return Task.FromResult(CreatedContentResult.Updated());
        }

        /// <summary>
        /// update language content of current provider, if needed
        /// </summary>
        /// <param name="content">original content to update</param>
        /// <returns></returns>
        public async Task<CreatedContentResult> OnAddLanguageContent(PageData content)
        {
            if (!_contentProvider.ContentUnderOriginalFolderOfProvider(content))
            {
                return CreatedContentResult.Empty;
            }
            return await RemoveItem(content.ContentLink, false, new List<string>() { content.Language.Name });
        }

        private async Task RemoveItemFromPermanentLink(Guid contentGuid)
        {
            _permanentLinkMapper.Unregister(new List<Guid>() { contentGuid });
            await Task.Delay(200);
        }

        /// <summary>
        /// Remove content cache and permanent link of a content reference
        /// </summary>
        /// <param name="contentReference"></param>
        private void RemoveCacheOfReference(ContentReference contentReference)
        {
            _contentCacheHandler.RemoveContent(contentReference);
            RemoveItemFromPermanentLink(contentReference).Wait();
        }

        private Task RemoveCacheOfReferenceAsync(ContentReference contentReference)
        {
            _contentCacheHandler.RemoveContent(contentReference);
            return RemoveItemFromPermanentLink(contentReference);
        }

        /// <summary>
        /// Remove content cache of original content Reference and cache of mapped reference
        /// </summary>
        /// <param name="providerRef">provider content reference need to remove cache</param>
        /// <param name="removeOriginVersion">remove original version</param>
        private void RemoveProviderCacheOfReference(ref ContentReference providerRef, bool removeOriginVersion = true)
        {
            //remove provider reference
            _contentProvider.MakeSureReferenceInProvider(ref providerRef);
            RemoveCacheOfReference(providerRef);
            if (removeOriginVersion)
            {
                //remove origin reference
                var originRef = ProviderContentHelper.CreateOriginReference(providerRef);
                Task RemoveCache(ContentReference refer)
                {
                    RemoveCacheOfReference(refer);
                    return Task.CompletedTask;
                }
                // remove cache of all ancestors, to make sure provider get latest content of global site
                var ancestorCacheTask = _contentRepository.GetAncestors(originRef)
                    .Select(m => RemoveCache(m.ContentLink)).ToList();
                ancestorCacheTask.Add(RemoveCache(originRef));
                Task.WhenAll(ancestorCacheTask);
            }
        }

        /// <summary>
        /// remove permanent link cache for content reference of current provider
        /// </summary>
        /// <param name="contentReference">content reference needs to remove permanent link</param>
        /// <returns></returns>
        private Task RemoveItemFromPermanentLink(ContentReference contentReference)
        {
            var guid = _contentProvider.GetProviderGuid(contentReference);
            return RemoveItemFromPermanentLink(guid);
        }

        #endregion

        #region Validate content

        /// <summary>
        /// check if content can copy to mini site or not
        /// </summary>
        /// <param name="content">global site content</param>
        /// <returns>true if content can be copied to mini site</returns>
        public bool IsValidate(IContent content)
        {
            // only leaf node need to check content type tag
            return !ProviderHelper.IsLeafContent(content.ContentLink) || InternalValidate(content);
        }


        /// <summary>
        /// Get all items that can be copied to mini sites
        /// </summary>
        /// <param name="contentReferences">content references of global site</param>
        /// <returns>List content setting represent for item can be copied to mini sites</returns>
        public IList<ContentSetting> GetValidItems(IEnumerable<ContentReference> contentReferences)
        {
            return _contentRepository.GetItems(contentReferences.Select(m => ProviderContentHelper.CreateOriginReference(m)), LanguageSelector.MasterLanguage())
                 .OfType<PageData>().Select(GetOrCreateContentSetting).Where(m => m.ContentIsValid()).ToList();

        }

        /// <summary>
        /// create content setting of a content reference
        /// </summary>
        /// <param name="contentLink">content link</param>
        /// <returns>Content setting of content link</returns>
        public ContentSetting GetOrCreateContentSetting(ContentReference contentLink)
        {
            var contentKey = GetContentCacheKey(contentLink);
            if (_instanceCache.TryGet<ContentSetting>(contentKey, ReadStrategy.Immediate, out var cacheSetting))
            {
                return cacheSetting;
            }
            return _contentRepository.TryGet<PageData>(contentLink, out var content)
                ? GetOrCreateContentSetting(content)
                : ContentSetting.InValidSetting();
        }


        /// <summary>
        /// Get or Create content setting from cms global content
        /// </summary>
        /// <param name="page">Global page data</param>
        /// <returns>Content setting information of page data</returns>
        public ContentSetting GetOrCreateContentSetting(PageData page)
        {
            var contentKey = GetContentCacheKey(page.ContentLink);
            if (_instanceCache.TryGet<ContentSetting>(contentKey, ReadStrategy.Immediate, out var cacheSetting))
            {
                return cacheSetting;
            }

            // if content is not valid ()
            if (!IsValidate(page) || !_contentProvider.ContentUnderOriginalFolderOfProvider(page))
            {
                return new ContentSetting()
                {
                    ContentIsUnderOriginFolderOfProvider = false,
                };
            }

            var isLeafContent = ProviderHelper.IsLeafContent(page.ContentLink);
            cacheSetting = CreateContentSetting(page, isLeafContent);
            cacheSetting.ContentIsUnderOriginFolderOfProvider = true;

            var cacheAncestorsKey = page.Ancestors().Select(m => new ContentReference(m))
                .Select(m => _cacheKeyCreator.CreateCommonCacheKey(m)).ToList();
            cacheAncestorsKey.Add(_cacheKeyCreator.CreateCommonCacheKey(page.ContentLink));
            cacheAncestorsKey.Add(_cacheKeyCreator.CreateCommonCacheKey(new ContentReference(_contentProvider.OwnerSettingPageId)));
            _instanceCache.Insert(contentKey, cacheSetting, new CacheEvictionPolicy(expiration: TimeSpan.FromHours(2), CacheTimeoutType.Absolute, cacheKeys: cacheAncestorsKey));

            return cacheSetting;
        }
        private ContentSetting CreateContentSetting(PageData page, bool isLeafNode)
        {

            var cacheSetting = new ContentSetting
            {
                OriginId = page.ContentLink.ID,
                IsLeaf = isLeafNode
            };
            
            // get site setting of current content provider
            var newsProviderSetting =
                _newsProviderSettingService.GetCacheNewsProviderSetting(_contentProvider.OwnerSettingPageId);

            var contentLanguages = page.ExistingLanguages.Select(m => m.Name).ToList();
            var settingExistingLanguages = _newsProviderSettingService.GetLanguageFromSetting(newsProviderSetting).Intersect(contentLanguages).ToList();

            // if content is not leaf node (has children content),
            // force copy to mini site (if content language is not enable => master language to page will be copied to mini site)
            if (!isLeafNode && !settingExistingLanguages.Contains(page.MasterLanguage.Name))
            {
                settingExistingLanguages.Add(page.MasterLanguage.Name);
            }

            cacheSetting.HasValidChildren = isLeafNode || HasValidDescendants(page, _newsProviderSettingService.GetLanguageFromSetting(newsProviderSetting));

            cacheSetting.ExistingLanguages = settingExistingLanguages;
            if (settingExistingLanguages.Any())
            {
                cacheSetting.MasterLang = settingExistingLanguages.Contains(page.MasterLanguage.Name)
                    ? page.MasterLanguage.Name
                    : settingExistingLanguages.FirstOrDefault();
            }

            return cacheSetting;
        }

        /// <summary>
        /// Check if content has any descendants in specific languages
        /// </summary>
        /// <param name="content">content need to check</param>
        /// <param name="enableLanguages">available languages of descendants</param>
        /// <returns>true if content has any descendants in list languages</returns>
        private bool HasValidDescendants(IContent content, ICollection<string> enableLanguages)
        {
            if (content is not PlaceholderPage)
            {
                return true;
            }

            if (!enableLanguages.Any())
            {
                return false;
            }
            var descendents = _contentRepository.GetItems(_contentRepository.GetDescendents(content.ContentLink),
                    LanguageSelector.MasterLanguage())
                .OfType<PublicContentPage>().ToList();
            var leafItems = descendents.Where(item =>
            {

                var itemHasValidLanguage = item.ExistingLanguages.Any(m => enableLanguages.Contains(m.Name));
                if (!itemHasValidLanguage)
                {
                    return false;
                }
                var itemNotIsParentOfOthers = descendents.All(m => !m.ParentLink.Equals(item.ContentLink));
                return itemNotIsParentOfOthers;
            }).Where(InternalValidate).ToList();

            return leafItems.Any();
        }

        /// <summary>
        /// Check if content is valid to copy to this provider
        /// based on market tag, content type tags
        /// </summary>
        /// <param name="content">content of global need to check valid state</param>
        /// <returns>true if content is valid</returns>
        private bool InternalValidate(IContent content)
        {
            // get current provider setting from site settings
            var newsProviderSetting =
                _newsProviderSettingService.GetCacheNewsProviderSetting(_contentProvider.OwnerSettingPageId);
            // collect all validator handler that has been registered
            var validateServices = ServiceLocator.Current.GetAllInstances<IContentValidate>();
            // using validator handlers to check if content is valid, if any validate return false => content isn't valid
            return validateServices.All(validateService => validateService.IsValidate(content, newsProviderSetting));
        }

        /// <summary>
        /// Create content setting cache key from content reference
        /// </summary>
        /// <param name="contentReference">content link to create content setting</param>
        /// <returns>key of content setting</returns>
        private string GetContentCacheKey(ContentReference contentReference)
        {
            return $"_news_provider_{_contentProvider.OwnerSettingPageId}_{contentReference.ID}";
        }

        /// <summary>
        /// Short copied information of global content
        /// </summary>
        public class ContentSetting
        {
            public static ContentSetting InValidSetting() => new()
            {
                ContentIsUnderOriginFolderOfProvider = false,
                IsValid = false
            };
            
            /// <summary>
            /// represent if global content can be copied to mini site or not
            /// </summary>
            public bool IsValid { get; set; } = false;
            
            /// <summary>
            /// content is leaf node
            /// </summary>
            public bool IsLeaf { get; set; } = false;
            
            /// <summary>
            /// master language of content
            /// </summary>
            public string MasterLang { get; set; } = "en";
            
            /// <summary>
            /// languages ò 
            /// </summary>
            public IList<string> ExistingLanguages { get; set; } = new List<string>();
            
            /// <summary>
            /// Origin content is under Global site mapped folder or not
            /// </summary>
            public bool ContentIsUnderOriginFolderOfProvider { get; set; } = false;
            
            /// <summary>
            /// Global Content link id
            /// </summary>
            public int OriginId { get; set; }
            
            /// <summary>
            /// represent if content page has children or not
            /// </summary>
            public bool HasValidChildren { get; set; } = true;

            /// <summary>
            /// check if content is valid for cloning
            /// </summary>
            /// <returns></returns>
            public bool ContentIsValid()
            {
                // content is valid if content under mapped global folder and has children 
                return ExistingLanguages?.Any() == true && ContentIsUnderOriginFolderOfProvider && HasValidChildren;
            }
        }

        #endregion

    }
}
