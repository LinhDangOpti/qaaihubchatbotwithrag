using EPiServer;
using EPiServer.Core;
using EPiServer.Data.Dynamic;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Metadata
{
    [ServiceConfiguration(typeof(IMetadataService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class MetadataService : IMetadataService
    {
        private readonly ILogger _logger = LogManager.GetLogger(typeof(MetadataService));
        private readonly IMetadataSettingService _metadataSettingService;
        private readonly IContentRepository _contentRepository;
        private MetadataSettingModel _metadataSetting;

        protected MetadataSettingModel MetadataSetting =>
            _metadataSetting ??= _metadataSettingService.GetSettingModel();

        public MetadataService(IMetadataSettingService metadataSettingService, IContentRepository contentRepository)
        {
            _metadataSettingService = metadataSettingService;
            _contentRepository = contentRepository;
        }

        public Task AppendRelatedPages(SiteBlockData siteBlockData)
        {
            try
            {
                if (siteBlockData == null)
                {
                    return Task.CompletedTask;
                }

                var modifyDate = DateTime.Now;

                var pages = siteBlockData.GetPageIncludeBlock(_contentRepository);

                return AppendPendingPublishPages(pages, modifyDate);
            }
            catch (Exception e)
            {
                _logger.Error("Append content errors", e);
                return Task.CompletedTask;
            }
        }

        public async Task AppendPendingPublishPages(IEnumerable<PublicContentPage> pages, DateTime modifyDate)
        {
            try
            {
                var store = typeof(MetadataModel).GetOrCreateStore();
                foreach (var page in pages)
                {
                    if (MetadataSetting?.Languages.Contains(page.Language.Name) != true)
                    {
                        continue;
                    }

                    var condition = MetadataHelper.BuildCondition(page);
                    var existedPage = store.Find<MetadataModel>(condition).FirstOrDefault();
                    await Task.Run(() =>
                    {
                        if (existedPage != null)
                        {
                            if (existedPage.ModifiedDate < modifyDate)
                            {
                                existedPage.ModifiedDate = modifyDate;
                                store.Save(existedPage, existedPage.Id);
                            }
                        }
                        else
                        {
                            store.Save(new MetadataModel()
                            {
                                ContentLink = page.ContentLink.ToReferenceWithoutVersion().ToString(),
                                Name = page.Name,
                                Language = page.Language.Name,
                                ModifiedDate = modifyDate,
                            });
                        }
                    });
                }

                UpdateModifiedDate(modifyDate);
            }
            catch (Exception e)
            {
                _logger.Error($"{nameof(AppendPendingPublishPages)} errors", e);
            }
        }

        public bool DeleteQueuePage(MetadataModel page, ref DateTime modifyDate)
        {
            try
            {
                var ddsStore = typeof(MetadataModel).GetOrCreateStore();
                var existedItem = ddsStore.Find<MetadataModel>(MetadataHelper.BuildCondition(page)).FirstOrDefault();
                if (existedItem != null)
                {
                    ddsStore.Delete(existedItem);
                }

                modifyDate = DateTime.Now;
                return true;
            }
            catch (Exception e)
            {
                _logger.Error($"Metadata Plugin Error", e);
                return false;
            }
        }

        public void UpdateModifiedDate(DateTime dateTime)
        {
            var modifyDds = typeof(ModifierModel).GetOrCreateStore();
            var modifyItem = modifyDds.Items<ModifierModel>().FirstOrDefault();
            if (modifyItem == null)
            {
                modifyDds.Save(new ModifierModel()
                {
                    ModifyDate = dateTime,
                });
                return;
            }

            if (!(modifyItem.ModifyDate < dateTime))
            {
                return;
            }

            modifyItem.ModifyDate = dateTime;
            modifyDds.Save(modifyItem, modifyItem.Id);
        }

        public IEnumerable<PublicContentPage> GetPagesInQueue()
        {
            try
            {
                var allPages = new List<PublicContentPage>();
                var allPagesDDs = GetQueueRelatedPages();

                var allContentRef = allPagesDDs
                    ?.Select(m => new {ContentLink = new ContentReference(m.ContentLink), m.Language})
                    .Where(m => MetadataSetting.Languages?.Contains(m.Language) == true)
                    .ToList();

                if (allContentRef?.Any() != true)
                {
                    return allPages;
                }

                foreach (var languagePages in allContentRef.GroupBy(m => m.Language))
                {
                    var pagesInLang = _contentRepository.GetItems(languagePages.Select(c => c.ContentLink),
                            new CultureInfo(languagePages.Key))
                        .OfType<PublicContentPage>().ToList();
                    allPages.AddRange(pagesInLang);
                }

                return allPages;
            }
            catch (Exception e)
            {
                _logger.Error($"get page in queue {nameof(GetPagesInQueue)} error", e);
                return new List<PublicContentPage>(0);
            }
        }

        public IEnumerable<MetadataModel> GetQueueRelatedPages()
        {
            var ddsStore = typeof(MetadataModel).GetOrCreateStore();
            return ddsStore.LoadAll<MetadataModel>();
        }

        public DateTime GetModifiedDate()
        {
            var modifyDds = typeof(ModifierModel).GetOrCreateStore();
            var modifyItem = modifyDds.LoadAll<ModifierModel>().FirstOrDefault();

            if (modifyItem != null)
            {
                return modifyItem.ModifyDate;
            }

            var modifyDate = DateTime.Now;
            UpdateModifiedDate(modifyDate);
            return modifyDate;
        }
    }
}