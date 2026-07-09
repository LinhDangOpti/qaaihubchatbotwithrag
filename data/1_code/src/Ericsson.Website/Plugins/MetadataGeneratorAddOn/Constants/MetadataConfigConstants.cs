using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants
{
    public class MetadataConfigConstants
    {
        public static string ShouldLoadLatestVersionOfContent = "ShouldLoadLatestVersionOfContent";
        public static string MetadataSpecialBlockParam = "editContentLink";
        public static string MetadataSpecialPageParam = "editPageLink";
        public static string MetadataPartialRouteSegment = "metadata-preview";
        public static string MetadataPartialRoutePreviewParam = "previewContent";
        public static string MetadataPartialRouteBlockLanguageParam = "blocklanguage";
        public static string MetadataPartialRoutePageLanguageParam = "pagelanguage";

        public static string MetadataFieldName = nameof(PublicContentPage.MetaKeywordWordCloud);
    }
}
