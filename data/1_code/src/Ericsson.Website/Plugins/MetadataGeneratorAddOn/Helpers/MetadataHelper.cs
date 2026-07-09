using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers
{
    public static class MetadataHelper
    {
        public static string ContentLinkKey = nameof(MetadataModel.ContentLink);
        public static string LanguageKey = nameof(MetadataModel.Language);
        public static Dictionary<string, object> BuildCondition(PublicContentPage page)
        {
            return new Dictionary<string, object>()
            {
                {ContentLinkKey,page.ContentLink.ToReferenceWithoutVersion().ToString()},
                {LanguageKey,page.Language.Name}
            };
        }

        public static Dictionary<string, object> BuildCondition(MetadataModel metadata)
        {
            return new Dictionary<string, object>()
            {
                {ContentLinkKey,metadata.ContentLink},
                {LanguageKey,metadata.Language}
            };
        }


        public static IEnumerable<PublicContentPage> GetPageIncludeBlock(this SiteBlockData block,
            IContentRepository contentRepository = null, int dept = 0,
            int maxDeptToGetRelated = PopulateWordCloudConstants.MaxGetRelatedLevel)
        {
            if (dept > maxDeptToGetRelated)
            {
                return new List<PublicContentPage>();
            }

            contentRepository ??= ServiceLocator.Current.GetInstance<IContentRepository>();
            var result = new List<PublicContentPage>();

            var referencesByLanguage = contentRepository.GetReferencesToContent((block as IContent).ContentLink, false)
                .GroupBy(m => m.OwnerLanguage);

            foreach (var reference in referencesByLanguage)
            {
                var lstItemByLanguage = contentRepository.GetItems(reference.Select(m => m.OwnerID.ToReferenceWithoutVersion()), reference.Key).ToList();

                var addedPages = lstItemByLanguage.OfType<PublicContentPage>();
                AddNonExistedItemToList(result, addedPages);

                foreach (var siteBlockData in lstItemByLanguage.OfType<SiteBlockData>())
                {
                    var nestedParent = siteBlockData.GetPageIncludeBlock(contentRepository, dept + 1, maxDeptToGetRelated);
                    AddNonExistedItemToList(result, nestedParent);
                }
            }

            return result;
        }

        public static void AddNonExistedItemToList<T>(List<T> pageList, IEnumerable<T> addedList) where T : PublicContentPage
        {
            pageList.AddRange(addedList
                .Where(page1 => pageList.All(page2 => !(page1.ContentLink.ID == page2.ContentLink.ID
                && page1.Language.Name == page2.Language.Name))));
        }

        public static void InitializeConfigurationPerRequest(this HttpContext context)
        {
            var listItems = context.Request.Query["contentLink"];
        }

        public static IContent GetLatestVersionOfContent<T>(this ContentReference contentReference,
            string specialLanguage, IContentRepository contentRepository,
            IContentVersionRepository contentVersionRepository)
        where T : PublicContentPage
        {
            var latestItemVersion =
                contentReference.GetLatestContentReferenceVersion(specialLanguage, contentVersionRepository);

            var latestVersionOfContent = contentRepository.Get<IContent>(latestItemVersion, new CultureInfo(specialLanguage)) as T;
            return latestVersionOfContent;
        }

        public static ContentReference GetLatestContentReferenceVersion(this ContentReference contentReference, string specialLanguage, IContentVersionRepository contentVersionRepository)
        {
            var latestItemVersion = contentVersionRepository.List(contentReference, specialLanguage)
                .OrderByDescending(m => m.Saved)
               .FirstOrDefault(m => m.Status == VersionStatus.Published
                                     || m.IsCommonDraft && m.Status == VersionStatus.CheckedOut);

            return latestItemVersion?.ContentLink ?? contentReference;
        }

        public static string BuildMetaPreviewUrl(PageData page, SiteBlockData relatedBlock = null)
        {
            return BuildMetaPreviewUrlBuilder(page, relatedBlock).ToString();
        }

        public static UrlBuilder BuildMetaPreviewUrlBuilder(PageData page, SiteBlockData relatedBlock = null)
        {
            var url = $"/{page.Language.Name}/{MetadataConfigConstants.MetadataPartialRouteSegment}/{page.ContentLink.ID}";
            var urlBuilder = new UrlBuilder(url);
            urlBuilder.QueryCollection.Add(MetadataConfigConstants.MetadataPartialRoutePageLanguageParam, page.Language.Name);

            if (relatedBlock is not IContent content)
            {
                return urlBuilder;
            }

            var blockLang = (relatedBlock as ILocalizable)?.Language?.Name ?? page.Language.Name;

            urlBuilder.QueryCollection.Add(MetadataConfigConstants.MetadataPartialRouteBlockLanguageParam, blockLang);
            urlBuilder.QueryCollection.Add(MetadataConfigConstants.MetadataSpecialBlockParam, content.ContentLink.ID.ToString());

            return urlBuilder;
        }
    }
}
