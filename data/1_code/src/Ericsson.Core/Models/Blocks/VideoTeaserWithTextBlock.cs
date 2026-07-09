using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "F6C7D1D4-8B4E-4C7E-B3A2-9E2D8E6C7D1D", Order = 60, GroupName = TypeGroupNames.MWC)]
[SiteImageUrl(StaticGraphicsFolderPath + "highlighted-teaser-block.png")]
public class VideoTeaserWithTextBlock : SiteBlockData, IFullWidthBlock, IHasQBankKalturaPicker
{
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 10)]
    public virtual string EyebrowHeading { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 20)]
    public virtual XhtmlString Heading { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 30)]
    [UIHint("KalturaIdPicker")]
    public virtual string VideoEntry { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 40)]
    [UIHint(QbankHint.QBankMedia)]
    public virtual ContentReference Video { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 50)]
    [UIHint(QbankHint.QBankMedia)]
    public virtual ContentReference BackgroundImage { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 60)]
    public virtual string BackgroundImageAltText { get; set; }

    #region IHasQBankKalturaPicker

    [JsonIgnore]
    [ScaffoldColumn(false)]
    public ContentReference QBankMediaFile
    {
        get => Video;
        set => Video = value;
    }

    [CultureSpecific]
    [ScaffoldColumn(false)]
    public virtual string QBankKalturaId { get; set; }

    [CultureSpecific]
    [ScaffoldColumn(false)]
    public virtual string KalturaMediaInformation { get; set; }

    public string GetKalturaId()
    {
        return QBankKalturaId;
    }

    #endregion
}