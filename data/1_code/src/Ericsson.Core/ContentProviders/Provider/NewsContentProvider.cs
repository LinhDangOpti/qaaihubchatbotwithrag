using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Internal;
using EPiServer.Filters;
using EPiServer.Find;
using EPiServer.Find.Helpers;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Internal;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.PropertyDefinition;
using Ericsson.Core.ContentProviders.Services;
using Ericsson.Core.ContentProviders.Services.SettingServices;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;

namespace Ericsson.Core.ContentProviders.Provider
{
    /// <summary>
    /// external provider, use for cloning content from global site to mini sites
    /// </summary>
    public class NewsContentProvider : ContentProvider
    {
        private readonly ILogger _logger = LogManager.GetLogger(typeof(NewsContentProvider));
        public readonly NewsProviderService ContentProviderService;
        private readonly PermanentLinkMapper _permanentLinkMapper;
        private readonly IContentRepository _contentRepository;
        private readonly NameValueCollection _parameters = new();
        private readonly DefaultContentProviderDatabase _contentProviderDatabase;
        public readonly int OwnerSettingPageId;
        private readonly IClient _findClient;

        public NewsContentProvider(IMappedProvider mappedProvider, int settingsPageId)
        {
            _permanentLinkMapper = ServiceLocator.Current.GetInstance<PermanentLinkMapper>();
            _findClient = ServiceLocator.Current.GetInstance<IClient>();
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _contentProviderDatabase = ServiceLocator.Current.GetInstance<DefaultContentProviderDatabase>();
            ContentProviderService = new NewsProviderService(this);

            MappedProvider = mappedProvider;
            OwnerSettingPageId = settingsPageId;
            Initialize();
        }

        /// <summary>
        /// Content root guid 
        /// </summary>
        public Guid EntryGuid { get; private set; }

        /// <summary>
        /// list enable languages for current providers
        /// </summary>
        public IList<string> AvailableLanguages => ServiceLocator.Current.GetInstance<INewsProviderSettingService>().GetLanguageFromCacheSetting(OwnerSettingPageId);

        public override NameValueCollection Parameters => _parameters;

        public override string ProviderKey => MappedProvider?.GetProviderKey();

        public override ContentProviderCapabilities ProviderCapabilities => ContentProviderCapabilities.MultiLanguage | ContentProviderCapabilities.Wastebasket;

        /// <summary>
        /// mapped information including global folder, mapped mini site folder
        /// </summary>
        public IMappedProvider MappedProvider { get; set; }

        protected Dictionary<string, List<string>> ContentOfProviderWithAvailableLanguages = new();

        private void Initialize()
        {
            if (MappedProvider == null)
            {
                throw new NotSupportedException("Provider setting need to be set before initialize");
            }

            if (MappedProvider.ToFolder.CompareToIgnoreWorkID(MappedProvider.FromFolder))
            {
                throw new NotSupportedException("Entry root and clone root cannot be set to the same content reference");
            }

            if (_contentRepository.TryGet<IContent>(MappedProvider.ToFolder, out var content))
            {
                if (_contentRepository.GetChildren<IContent>(content.ContentLink).Any() && content.ContentLink.ProviderName != ProviderKey)
                {
                    throw new NotSupportedException("Unable to create ClonedContentProvider, the toRoot property must point to leaf content (without children)");
                }
                EntryGuid = content.ContentGuid;
                AddContentToCache(content);
            }

            _parameters.Add(ContentProviderParameter.EntryPoint, MappedProvider.ToFolder.ID.ToString(CultureInfo.InvariantCulture));
        }

        #region Provider Base implement

        #region Resolve content

        protected override ContentResolveResult ResolveContent(Guid contentGuid)
        {
            var correspondingRef = this.GetIdFromGuid(contentGuid);
            return ContentReference.IsNullOrEmpty(correspondingRef)
                ? null
                : ResolveContent(correspondingRef);
        }

        protected override ContentResolveResult ResolveContent(ContentReference contentLink)
        {
            var contentInProvider = LoadContent(contentLink, LanguageSelector.MasterLanguage());
            if (contentInProvider == null)
            {
                return base.ResolveContent(contentLink);
            }
            var guidInProvider = this.GetProviderGuid(contentLink);
            return new ContentResolveResult()
            {
                ContentLink = contentLink,
                UniqueID = guidInProvider,
                ContentUri = this.ConstructContentUri(contentInProvider.ContentTypeID, contentLink, guidInProvider)
            };
        }

        protected override Uri ConstructContentUri(int contentTypeId, ContentReference contentLink, Guid contentGuid)
        {
            if (!contentLink.CompareToIgnoreWorkID(MappedProvider.ToFolder))
            {
                contentLink.ProviderName = ProviderKey;
            }

            return base.ConstructContentUri(contentTypeId, contentLink, contentGuid);
        }

        #endregion

        #region Load Content

        protected override IEnumerable<IContent> LoadContents(IList<ContentReference> contentReferences, ILanguageSelector selector)
        {
            try
            {
                var languageId = GetLanguageId(selector);
                var resultContents = new List<IContent>();
                // load directly content from database, then create content of news provider
                _contentProviderDatabase.LoadSpecificContentInstances(contentReferences, languageId)
                    .ForEach(item =>
                    {
                        var addedItem = CreateContentOfProvider(item as PageData);
                        if (addedItem != null)
                        {
                            resultContents.Add(addedItem);
                        }
                    });

                return resultContents;
            }
            catch (Exception e)
            {
                _logger.Error("load contents of news provider error", e);
                throw;
            }
        }

        protected override IContent LoadContent(ContentReference contentLink, ILanguageSelector languageSelector)
        {
            try
            {
                if (ContentReference.IsNullOrEmpty(contentLink) || contentLink.ID == 0)
                {
                    _logger.Error("Content link is not valid");
                    throw new Exception("Content link is not valid");
                }

                // always get publish version
                var originalContentLink = new ContentReference(contentLink.ID, 0);
                if (!_contentRepository.TryGet<PageData>(originalContentLink, languageSelector.Language, out var content))
                {
                    return null;
                }

                return CreateContentOfProvider(content);
            }
            catch (Exception e)
            {
                _logger.Error("Load content error", e);
                throw;
            }

        }

        protected override IList<GetChildrenReferenceResult> LoadChildrenReferencesAndTypes(ContentReference contentLink, string languageID, out bool languageSpecific)
        {
            languageSpecific = false;
            try
            {
                // in case map folder existed and has specific children
                if (MappedProvider.ChildrenReferences?.Any() == true && contentLink.ID == MappedProvider.ToFolder.ID)
                {
                    var languageId = GetLanguageId(languageID);
                    var childrenList = _contentProviderDatabase.LoadSpecificContentInstances(
                        MappedProvider.ChildrenReferences.Distinct().ToList(),
                        languageId).ToList();
                    var result = childrenList.Select(m =>
                    {
                        var cloneContentLink = this.CreateProviderContentReference(m.ContentLink);
                        return new GetChildrenReferenceResult()
                        {
                            ContentLink = cloneContentLink,
                            //IsLeafNode = m is NewsItemBasePage,
                            ModelType = m.GetType()
                        };
                    }).ToList();
                    return GetValidReferenceResults(result);
                }

                // if content is mapped folder of mini site, won't create content reference of current news provider
                contentLink = contentLink.CompareToIgnoreWorkID(MappedProvider.ToFolder)
                    ? MappedProvider.FromFolder
                    : contentLink;
                var cloneRef = new ContentReference(contentLink.ID, contentLink.WorkID);
                IList<GetChildrenReferenceResult> childrenReferenceResultList = _contentProviderDatabase
                    .LoadChildrenReferencesAndTypes(cloneRef.ID, languageID, out var parentSortOrder)
                    .Where(m => m.IsNotNull())
                    .Select(m =>
                    {
                        m.ContentLink = this.CreateProviderContentReference(m.ContentLink);
                        return m;
                    })
                    .ToList();
                languageSpecific = parentSortOrder == FilterSortOrder.Alphabetical;

                return GetValidReferenceResults(childrenReferenceResultList);
            }
            catch (Exception e)
            {
                _logger.Error("LoadChildrenReferencesAndTypes error", e);
                throw;
            }
        }

        private IList<GetChildrenReferenceResult> GetValidReferenceResults(IList<GetChildrenReferenceResult> results)
        {
            var validItems = ContentProviderService.GetValidItems(results.Select(m => m.ContentLink));
            return results.Where(m => validItems.Any(n => n.OriginId == m.ContentLink.ID)).ToList();
        }
        #endregion

        #region Content Creator

        private PageData CreateContentOfProvider(PageData originalPage)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(originalPage);
                var clone = originalPage.CreateWritableClone();
                var contentSetting = ContentProviderService.GetOrCreateContentSetting(originalPage);
                if (!contentSetting.ContentIsValid())
                {
                    return null;
                }

                var masterLang = new CultureInfo(contentSetting.MasterLang);
                var existingLangs = contentSetting.ExistingLanguages.Select(m => new CultureInfo(m)).ToList();
                if (!existingLangs.Contains(originalPage.Language))
                {
                    if (!_contentRepository.TryGet<PageData>(originalPage.ContentLink, masterLang, out var masterFallbackContent))
                    {
                        return null;
                    }

                    clone = masterFallbackContent.CreateWritableClone();
                }

                clone.MasterLanguage = masterLang;

                clone.ExistingLanguages = existingLangs;
                clone.ContentGuid = this.GetProviderGuid(originalPage.ContentLink);
                _permanentLinkMapper.Unregister(new List<Guid>() { originalPage.ContentGuid });

                // If original page was under the clone root, we make it appear to be under the entry root instead
                if (originalPage.ParentLink.CompareToIgnoreWorkID(MappedProvider.FromFolder) || MappedProvider.ChildrenReferences.Any(m => m.ID == originalPage.ContentLink.ID))
                {
                    clone.ParentLink.ID = MappedProvider.ToFolder.ID;
                }

                // All pages but the entry root should appear to come from this content provider
                if (!clone.ContentLink.CompareToIgnoreWorkID(MappedProvider.ToFolder))
                {
                    clone.ContentLink.ProviderName = ProviderKey;
                }

                // Unless the parent is the entry root, it should appear to come from this content provider
                if (!clone.ParentLink.CompareToIgnoreWorkID(MappedProvider.ToFolder))
                {
                    var parentLinkClone = clone.ParentLink.CreateWritableClone();

                    parentLinkClone.ProviderName = ProviderKey;

                    clone.ParentLink = parentLinkClone;
                }

                // This is integral to map the cloned page to this content provider
                clone.LinkURL = ConstructContentUri(originalPage.ContentTypeID, clone.ContentLink, clone.ContentGuid).ToString();

                return clone;
            }
            catch (Exception e)
            {
                _logger.Error("Create content of provider error", e);
                throw;
            }
        }


        #endregion

        private int GetLanguageId(ILanguageSelector selector) => selector.Language != null && !selector.Language.Equals(CultureInfo.InvariantCulture) ? DependencyHelper.LanguageBranchRepository.Load(selector.Language).ID : -1;

        #region Language helper

        private int GetLanguageId(string languageString) => string.IsNullOrWhiteSpace(languageString) ? -1 : DependencyHelper.LanguageBranchRepository.Load(new CultureInfo(languageString))?.ID ?? -1;
        
        #endregion

        #region Cache Helper

        protected override void SetCacheSettings(ContentReference contentReference, IEnumerable<GetChildrenReferenceResult> children, CacheSettings cacheSettings)
        {
            foreach (var child in children)
            {
                AddCache(new ContentReference(child.ContentLink.ID), cacheSettings);
            }
        }

        protected override void SetCacheSettings(IContent content, CacheSettings cacheSettings)
        {
            AddCache(content.ContentLink, cacheSettings);
        }

        private void AddCache(ContentReference contentLink, CacheSettings cacheSettings)
        {
            // custom dependencies cache of entry folder with original folder
            if (contentLink.ID == MappedProvider.ToFolder.ID && MappedProvider.FromFolder != null)
            {
                cacheSettings.CacheKeys.Add(
                    DependencyHelper.ContentCacheKeyCreator.CreateCommonCacheKey(MappedProvider.FromFolder));
                cacheSettings.CacheKeys.Add(
                    DependencyHelper.ContentCacheKeyCreator.CreateCommonCacheKey(
                        new ContentReference(OwnerSettingPageId)));
            }

            var pageCacheKey =
                DependencyHelper.ContentCacheKeyCreator.CreateCommonCacheKey(
                    new ContentReference(contentLink.ID));
            cacheSettings.CacheKeys.Add(pageCacheKey);
        }

        #endregion

        #endregion
    }
}