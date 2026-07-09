using EPiServer.Core;
using EPiServer.DataAbstraction;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages.Abstractions
{
    /// <summary>
    /// Base class for all page types, includes both public pages and pages without html view for readers.
    /// </summary>
    // 7723 'Simple address' should not be editable for editors. Default roles list = Global.CmsAdmins
    [ShowMetadataPropertyForRoles(new string[] { "PageExternalURL" })]
    public abstract class SitePageData : PageData, IIndexingDisable
    {
        [Display(Name = "Indexing disabled", GroupName = TabGroupNames.Settings, Order = 1000)]
        public virtual bool IndexingDisabled { get; set; }

        [Display(Name = "Exclude from external sitemap", Description = "The page will appear in Dotcom searches, but not in external search engine searches, when the checkbox is selected.", GroupName = TabGroupNames.Metadata, Order = 1010)]
        public virtual bool ExcludeFromSiteMap { get; set; }

        [PropertyEditRestriction(new string[] { "Administrators" })]
        [Display(GroupName = SystemTabNames.Settings, Order = 3560)]
        public virtual bool IncludeFeedbackToPage { get; set; }

    }
}