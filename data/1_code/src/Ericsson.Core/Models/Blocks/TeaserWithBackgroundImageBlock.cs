using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.PropertyDefinitions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using static Ericsson.Core.Global;
using QbankWeb = Qbank.Connector.Core.Web;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "3DA49F18-15D1-4589-A4EA-B9AE83BC4C21", GroupName = TypeGroupNames.MWC)]
[SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
[DefaultDisplayOption(ContentAreaTags.FullWidth)]
public class TeaserWithBackgroundImageBlock : SiteBlockData, IFullWidthBlock
{
    [UIHint("LargeTextBox")]
    [CultureSpecific]
    [Display(Order = 10, GroupName = TabGroupNames.Content)]
    public virtual string Heading { get; set; }
    
    [UIHint(UIHint.Textarea)]
    [CultureSpecific]
    [Display(Order = 20, GroupName = TabGroupNames.Content)]
    public virtual string Text { get; set; }
    
    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [CultureSpecific]
    [BackingType(typeof(PropertyLongUrl))]
    [Display(Order = 30, GroupName = TabGroupNames.Content)]
    public virtual Url ButtonLink { get; set; }

    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [CultureSpecific]
    [Display(Order = 40, GroupName = TabGroupNames.Content)]
    public virtual string ButtonLabel { get; set; }
    
    [CultureSpecific]
    [Display(Order = 50, GroupName = TabGroupNames.Content)]
    [AllowedTypes(typeof(TagPage))]
    [EnumerableRange(0, 3, "Category tags")]
    [CategoryContainerReference]
    [TagRestriction(IsCategoryTagAllowed = true)]
    public virtual IList<ContentReference> Tags { get; set; }
    
    [JsonIgnore]
    [UIHint(QbankWeb.UIHint.QBankMedia)]
    [CultureSpecific]
    [Display(Order = 70, GroupName = TabGroupNames.Content)]
    public virtual ContentReference BackgroundImage { get; set; }
    
    [CultureSpecific]
    [JsonIgnore]
    [UIHint(QbankWeb.UIHint.QBankMedia)]
    [UISetting(false)]
    [Display(Order = 80, GroupName = TabGroupNames.Content)]
    public virtual ContentReference Image { get; set; }
    
    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [CultureSpecific]
    [Display(Order = 90, GroupName = TabGroupNames.Content)]
    public virtual string ImageAltText { get; set; }

    [CultureSpecific]
    [Display(Order = 100, GroupName = TabGroupNames.Content)]
    [SelectOne(SelectionFactoryType = typeof(TeaserWithBackgroundImagePositionSelectionFactory))]
    public virtual string MediaPosition { get; set; }

    public override void SetDefaultValues(ContentType contentType)
    {
        base.SetDefaultValues(contentType);
        
        MediaPosition = "right";
    }
}