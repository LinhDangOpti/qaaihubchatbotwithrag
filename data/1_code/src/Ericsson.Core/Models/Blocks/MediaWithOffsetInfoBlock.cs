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
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Properties.MediaWithOffsetInfo;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "74679E8C-90F5-4A0E-AD7D-CACFDCA83497", GroupName = TypeGroupNames.MWC)]
[SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
[DefaultDisplayOption(ContentAreaTags.FullWidth)]
public class MediaWithOffsetInfoBlock : SiteBlockData, IHasQBankKalturaPicker, IFullWidthBlock, IYoutubeVideo
{
    [JsonIgnore]
    [UIHint(QbankHint.QBankMedia)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 10)]
    public virtual ContentReference QBankMediaFile { get; set; }

    [JsonIgnore]
    [CultureSpecific]
    [UIHint("KalturaIdPicker")]
    [Display(GroupName = TabGroupNames.Content, Order = 20)]
    public virtual string VideoEntry { get; set; }
    
    [CultureSpecific]
    [Display(Order = 30, GroupName = TabGroupNames.Content)]
    [UIHint(QbankHint.QBankMedia)]
    [UISetting(false)]
    public virtual ContentReference BackgroundImage { get; set; }
    
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 40)]
    public virtual string BackgroundImageAltText { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 50)]
    [SelectOne(SelectionFactoryType = typeof(TextBoxPositionSelectionFactory))]
    public virtual string TextBoxPosition { get; set; }
    
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 55)]
    public virtual bool IsWideTextBox { get; set; }
    
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 60)]
    public virtual string SubHeading { get; set; }
    
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 70)]
    public virtual string Heading { get; set; }
    
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 80)]
    [UIHint(UIHint.Textarea)]
    public virtual string Text { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 90)]
    [AllowedTypes(typeof(TagPage))]
    [EnumerableRange(0, 3, "Category tags")]
    [CategoryContainerReference]
    [TagRestriction(IsCategoryTagAllowed = true)]
    public virtual IList<ContentReference> Tags { get; set; }
    
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 100)]
    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    public virtual Url ButtonLink { get; set; }
    
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 110)]
    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    public virtual string ButtonText { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 120)]
    [UIHint(QbankHint.QBankMedia)]
    [UISetting(false)]
    public virtual ContentReference TextBoxBackgroundImage { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 130)]
    public virtual string TextBoxBackgroundImageAltText { get; set; }
    
    #region Import Tab
        
    [Editable(false)]
    [Display(GroupName = TabGroupNames.ImportData, Order = 10)]
    public virtual string Title { get; set; }
        
    [Editable(false)]
    [Display(GroupName = TabGroupNames.ImportData, Order = 20)]
    public virtual string UploadDate { get; set; }
        
    [Editable(false)]
    [Display(GroupName = TabGroupNames.ImportData, Order = 30)]
    public virtual string Duration { get; set; }
        
    [Editable(false)]
    [Display(GroupName = TabGroupNames.ImportData, Order = 40)]
    public virtual string Description { get; set; }
    
    [Editable(false)]
    [Display(GroupName = TabGroupNames.ImportData, Order = 50)]
    public virtual string ThumbnailUrl { get; set; }    
    #endregion

    public override void SetDefaultValues(ContentType contentType)
    {
        base.SetDefaultValues(contentType);
        
        TextBoxPosition = string.Empty;
    }
    
    [CultureSpecific]
    [ScaffoldColumn(false)]
    [NotShowInTranslationView]
    public virtual string QBankKalturaId { get; set; }
    
    [CultureSpecific]
    [ScaffoldColumn(false)]
    [NotShowInTranslationView]
    public virtual string KalturaMediaInformation { get; set; }
    
    public string GetKalturaId()
    {
        return VideoEntry;
    }
}