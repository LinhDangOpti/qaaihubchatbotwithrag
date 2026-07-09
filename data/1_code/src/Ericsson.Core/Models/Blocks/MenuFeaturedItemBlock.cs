using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Qbank.Connector.EpiCore.DataAnnotations;
using static Ericsson.Core.Global;
namespace Ericsson.Core.Models.Blocks
{

    [ContentType(GUID = "2049DC35-117C-4C6B-A139-7D2B5D6CF3BE", Description = "",
        Order = 20,
        GroupName = TypeGroupNames.Navigation)]
    [SiteImageUrl(StaticGraphicsFolderPath + "carousel-block.png")]
    [Access(Roles = AuthorizationRoleGroup.AdminGroup)]
    [AvailableForContentArea(ContentType = typeof(MenuItemPage))]
    [AvailableForContentArea(ContentType = typeof(MenuSubItemPage))]
    public class MenuFeaturedItemBlock : SiteBlockData, IHasMainImage, IHasFallbackImageAltText
    {
        [UIHint("LargeTextBox")]
        [Display(Order = 100, GroupName = TabGroupNames.Content)]
        public virtual string Heading { get; set; }
    
        [UIHint(UIHint.Textarea)]
        [Display(Order = 200, GroupName = TabGroupNames.Content)]
        public virtual string Text { get; set; }

        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Order = 300, GroupName = TabGroupNames.Content)]
        public virtual ContentReference MainImage { get; set; }
        
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [Display(Order = 400, GroupName = TabGroupNames.Content)]
        public virtual string AltText { get; set; }
        
        [Display(Order = 500, GroupName = TabGroupNames.Content)]
        public virtual Url Link { get; set; }
        
        [Ignore]
        [ScaffoldColumn(false)]
        public virtual string ImageCaption { get; set; }
        
        public bool NeedsFallbackAltText()
        {
            return string.IsNullOrWhiteSpace(AltText);
        }

        public ContentReference GetImageNeedsAltTextReference()
        {
            return MainImage;
        }

        public void SetFallbackImageAltText(string altText)
        {
            if (NeedsFallbackAltText())
            {
                AltText = altText;
            }
        }
    }
}