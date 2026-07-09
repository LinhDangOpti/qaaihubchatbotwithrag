using Ericsson.Core.Models.Properties.ContentAreaWidth;

namespace Ericsson.Website.Helpers
{
    /// <summary>
    /// Common HTML helper methods for front-end website. Helper methods with dependencies to the front-end project can be place here if they cannot be placed in Ericsson.Core project.
    /// </summary>
    public static class HtmlRenderHelpers
    {
        public static string GetContentAreaWithCssClass(string width, bool isHeadingContainer = false)
        {
            var containerCssClass = "container";

            if (isHeadingContainer)
                return containerCssClass;

            return string.Equals(width, ContentAreaWidthConstant.FullValue) ? "container-full no-gap" : containerCssClass;
        }

        public static string GetNarrowRowCssClass(string width)
        {
            return string.Equals(width, ContentAreaWidthConstant.NarrowValue) ? "justify-content-center" : string.Empty;
        }

        public static string GetNarrowColumnWidths(string width, bool isHeadingRow = false, bool hasNarrowContainer = false)
        {
            var fallbackClasses = isHeadingRow ? "sm-12 lg-10" : "";
            var narrowClasses = hasNarrowContainer ? "container--narrow sm-8 lg-6" : "sm-8 lg-6";

            return string.Equals(width, ContentAreaWidthConstant.NarrowValue) ? narrowClasses : fallbackClasses;
        }
        
    }
}