using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using EPiServer.Core;
using EPiServer.Data.Dynamic;
using EPiServer.Find.Cms;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using HtmlAgilityPack;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers
{
    public class PopulateWordCloudHelper
    {
        public static IList<PublicContentPage> FilterWordCloudPages(IEnumerable<IContent> contents)
        {
            return contents.OfType<PublicContentPage>().Where(FilterWordCloudPage).ToList();
        }

        public static bool FilterWordCloudPage(IContent content)
        {
            return content is PublicContentPage {IsDeleted: false} publicContentPage &&
                   publicContentPage.Language.Name == "en" &&
                   publicContentPage.IsContentPublished() //&& string.IsNullOrWhiteSpace(p.MetaKeywordWordCloud)
                   && publicContentPage.RolesWithReadAccess().Contains("Everyone");
        }

        public static IList<int> GetGeneratingTypesFromSettings(MetadataSettingModel settings)
        {
            var generateTypes = settings.TypesForGeneratingJob ?? new List<int>();

            if (!generateTypes.Any())
            {
                return new List<int>();
            }

            var migratedTypesFromSetting = GetMigratedTypes();
            if (!settings.GenereateOldType && migratedTypesFromSetting.Any())
            {
                generateTypes = generateTypes.Where(m => !migratedTypesFromSetting.Contains(m)).ToList();
            }

            return generateTypes;
        }

        public static IList<int> GetMigratedTypes()
        {
            return typeof(MetadataGeneratorMigratedDDSSetting).GetOrCreateStore()
                .LoadAll<MetadataGeneratorMigratedDDSSetting>().FirstOrDefault()?.MigratedTypes ?? new List<int>();
        }

        public static void SaveMigratedTypes(IList<int> migratedTypes)
        {
            try
            {
                var store = typeof(MetadataGeneratorMigratedDDSSetting).GetOrCreateStore();
                var existed = store.LoadAll<MetadataGeneratorMigratedDDSSetting>().FirstOrDefault() ??
                              new MetadataGeneratorMigratedDDSSetting();
                existed.MigratedTypes = migratedTypes;
                store.Save(existed);
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public static string ReplaceText(string text, string origin, string replacement)
        {
            while (text.IndexOf(origin, StringComparison.Ordinal) > -1)
            {
                text = text.Replace(origin, replacement);
            }

            return text;
        }

        public static string FormatInput(string html)
        {
            html = ReplaceText(html, "\n", ".");
            html = ReplaceText(html, "\r", ".");
            html = ReplaceText(html, "  ", " ");
            html = ReplaceText(html, ". ", ".");
            html = ReplaceText(html, "..", ".");
            html = html.Replace(".", ". ");
            return html;
        }

        public static string GetTextOfArea(HtmlNode htmlNode, string xPath)
        {
            var primaryContent = htmlNode.SelectSingleNode(xPath);
            return primaryContent == null ? string.Empty : FormatInput(primaryContent.InnerText);
        }

        public static void IgnoresCommonTagFromDocument(HtmlDocument document, CancellationToken cancellationToken)
        {
            IgnoresTagFromDocument(document, PopulateWordCloudConstants.IgnoreNodes, cancellationToken);
        }

        public static void IgnoresTagFromDocument(HtmlDocument document, IList<string> ignoreNodesSelector,
            CancellationToken cancellationToken)
        {
            foreach (var ignoreNode in ignoreNodesSelector)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
                var ignoreHtmlNodes = document.DocumentNode.SelectNodes($"{ignoreNode}")?.ToList() ??
                                      new List<HtmlNode>();
                foreach (var htmlNode in ignoreHtmlNodes)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return;
                    }
                    htmlNode.InnerHtml = string.Empty;
                }
            }
        }

        public static string GetTextBySelectedTagsFromDocument(HtmlDocument document, IList<string> selectedTags,
            bool shouldDecode = true)
        {
            var text = selectedTags.Aggregate(string.Empty,
                (currentValue, nodeSelector) => currentValue + GetTextOfArea(document.DocumentNode, nodeSelector));
            return shouldDecode ? HttpUtility.HtmlDecode(text) : text;
        }

        public static void CheckIfPluginState()
        {
            var settings = ServiceLocator.Current.GetInstance<IMetadataSettingService>()
                ?.GetSettingModel(false);

            if (settings?.DisablePlugin == true)
            {
                throw new Exception("Plugin is disabled, please enable at (/metadataConfiguration/Index)");
            }
        }
    }
}