using EPiServer.Core;
using EPiServer.Find.Cms.Conventions;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Services.Implementations.Search
{
    /// <summary>Custom convention to index contents in content area.</summary>
    public class ShouldIndexInContentAreaConvention: IShouldIndexInContentAreaConvention
    {
        public bool? ShouldIndexInContentArea(IContent contentInArea)
        {
            // Index public content page & blocks inside content area.
            if (contentInArea is PublicContentPage || contentInArea is SiteBlockData && 
                                               !(contentInArea is DividerBlock 
                                                 || contentInArea is MarketoBlock
                                                 || contentInArea is JavascriptBlock))
            {
                return true;
            }

            return false;
        }
    }
}
