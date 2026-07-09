using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Marketplace company page", GUID = "ECA9D386-A132-47C0-9251-E94D46F3C334",
        Description = "Displays partner info imported from SAP/Hybris.",
        Order = 20,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "channel-partner-page.jpg")]
    public class CompanyPage : PublicContentPage
    {
        [Editable(false)]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Description = "'Title' value from API", Order = 200, GroupName = TabGroupNames.ImportData)]
        public virtual string Title { get; set; }

        [Editable(false)]
        [CultureSpecific]
        [Display(Name = "Description", Description = "'Statement' value from API", Order = 300, GroupName = TabGroupNames.ImportData)]
        public virtual XhtmlString Statement { get; set; }

        [Editable(false)]
        [CultureSpecific]
        [Display(Name = "Partner ID", Description = "", Order = 400, GroupName = TabGroupNames.ImportData)]
        public virtual string Id { get; set; }

        [Editable(false)]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Partner web URL", Description = "'Homepage url' value from API", Order = 500, GroupName = TabGroupNames.ImportData)]
        public virtual string Link { get; set; }

        [Editable(false)]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Logo", Description = "", Order = 600, GroupName = TabGroupNames.ImportData)]
        public virtual string Logo { get; set; }

        [Editable(false)]
        [CultureSpecific]
        [Display(Name = "Badges area", Description = "", Order = 700, GroupName = TabGroupNames.ImportData)]
        public virtual IList<string> BadgeIds { get; set; }

        [Editable(false)]
        [GroupingHeader("Contact information")]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Main contact", Description = "", Order = 800, GroupName = TabGroupNames.ImportData)]
        public virtual string MainContact { get; set; }

        [Editable(false)]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Main contact email", Description = "", Order = 900, GroupName = TabGroupNames.ImportData)]
        public virtual string MainContactEmail { get; set; }

        [Editable(false)]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Marketing contact", Description = "", Order = 1000, GroupName = TabGroupNames.ImportData)]
        public virtual string MarketingContact { get; set; }

        [Editable(false)]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Marketing contact email", Description = "", Order = 1100, GroupName = TabGroupNames.ImportData)]
        public virtual string MarketingContactEmail { get; set; }

        [Editable(false)]
        [CultureSpecific]
        [Display(Name = "Created time", Description = "", Order = 1200, GroupName = TabGroupNames.ImportData)]
        public virtual string CreatedTime { get; set; }

        [Editable(false)]
        [CultureSpecific]
        [Display(Name = "Modified time", Description = "", Order = 1300, GroupName = TabGroupNames.ImportData)]
        public virtual string ModifiedTime { get; set; }

        #region Hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string Checksum { get; set; }

        #endregion

        #region Override properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            AppendBrowserTitleSuffix = false;
        }
    }
}