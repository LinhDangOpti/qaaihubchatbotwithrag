using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.Web;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Press release subscription form", GUID = "2B7A7F6E-F1E5-4DF4-98C1-51803A4EB690",
        Description = "Subscription form for user to subscribe Cision Press release.",
        Order = 25,
        GroupName = TypeGroupNames.Specialized, AvailableInEditMode = true)]
    [SiteImageUrl(StaticGraphicsFolderPath + "pr-subscription-block.png")]
    [DefaultDisplayOption(ContentAreaTags.FullWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.FullWidth)]
    public class PressReleaseSubscriptionFormBlock : SiteBlockData
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 10)]
        public virtual string Title { get; set; }

        [CultureSpecific]
        [Display(Order = 20)]
        [UIHint(UIHint.Textarea)]
        public virtual string Preamble { get; set; }

        [CultureSpecific]
        [Display(Order = 30)]
        public virtual XhtmlString SuccessMessage { get; set; }

        [CultureSpecific]
        [Display(Order = 50)]
        public virtual XhtmlString FailureMessage { get; set; }

        [CultureSpecific]
        [Display(Order = 100)]
        [Required]
        public virtual XhtmlString CheckboxLabel { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            CheckboxLabel = new XhtmlString("I consent to my personal data being stored and processed for the purposes of receiving information and content from Ericsson. <br />" +
                                            "I agree that my data is processed in the manner described in Ericsson’s privacy policy and I understand that I can unsubscribe, and revoke my data, at any time.");
        }
    }
}