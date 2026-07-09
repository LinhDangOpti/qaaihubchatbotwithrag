using EPiBootstrapArea;
using EPiServer;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.MarketoBlock;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Marketo", GUID = "65CD3D24-5C4F-4C0C-DE23-512361A96521",
        Description = "Create a Marketo form on the page.",
        Order = 5000,
        GroupName = EPiServer.Forms.Constants.FormElementGroup_Container)]
    [SiteImageUrl(StaticGraphicsFolderPath + "marketo-block.png")]
    [DefaultDisplayOption(ContentAreaTags.FullWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.FullWidth)]
    public class MarketoBlock : SiteBlockData, IAllowedInXhtmlString
    {
        [Display(GroupName = TabGroupNames.Content, Order = 100)]
        [Required]
        public virtual string FormId { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 150)]
        [SelectOne(SelectionFactoryType = typeof(RedirectOptionsSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string RedirectOptions { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 200)]
        public virtual Url RedirectUrl { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 250)]
        public virtual XhtmlString ThankYouMessage { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 300)]
        [SelectOne(SelectionFactoryType = typeof(MarketoSettingsSelectionFactory))]
        [Required]
        [NotShowInTranslationView]
        public virtual string MarketoSettings { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            RedirectOptions = MarketoRedirect.Url;
        }
    }
}