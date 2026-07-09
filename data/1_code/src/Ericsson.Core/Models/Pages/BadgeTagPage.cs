using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Marketplace badge page", GUID = "CA464421-EA68-4D39-B658-55494DBD4B00",
        Description = "For tagging partner product and company pages with badges",
        Order = 15,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "tag-page.jpg")]
    public class BadgeTagPage : SitePageData
    {
        [CultureSpecific]
        [Display(Name = "Heading", Description = "", Order = 90, GroupName = TabGroupNames.Content)]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [Display(Name = "Description", Description = "", Order = 95, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString Description { get; set; }

        [CultureSpecific]
        [Display(Name = "Unique ID", Description = "", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual string UniqueId { get; set; }

        [CultureSpecific]
        [Display(Name = "Tool tip", Description = "", Order = 200, GroupName = TabGroupNames.Content)]
        public virtual string Tooltip { get; set; }

        [CultureSpecific]
        [Display(Name = "Weight", Description = "SEO relevance value", Order = 300, GroupName = TabGroupNames.Content)]
        [Range(0, 100)]
        public virtual int Weight { get; set; }

        [CultureSpecific]
        [Display(Name = "Image", Description = "Badge URL used for block image company/partner page", Order = 400, GroupName = TabGroupNames.Content)]
        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference MainImage { get; set; }

        [CultureSpecific]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [Display(Name = "Alt text", Description = "", Order = 500, GroupName = TabGroupNames.Content)]
        public virtual string AltText { get; set; }

        [CultureSpecific]
        [Display(Name = "Icon", Description = "Badge icon URL used for pills", Order = 600, GroupName = TabGroupNames.Content)]
        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference Icon { get; set; }
    }
}