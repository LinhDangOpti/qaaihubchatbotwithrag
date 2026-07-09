using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.Core.Web;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "59CD43AC-5B2D-4D80-A522-DF1FC41AB3C1", GroupName = TypeGroupNames.MWC, Order = 135)]
[SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
public class QuoteWithHighlightedBackgroundBlock : SiteBlockData, IHasQBankKalturaPicker, IFullWidthBlock
{
    [CultureSpecific]
    [Display(Order = 10, GroupName = TabGroupNames.Content)]
    public virtual string QuoteText { get; set; }
    
    [CultureSpecific]
    [Display(Order = 30, GroupName = TabGroupNames.Content)]
    public virtual string AuthorName { get; set; }
    
    [CultureSpecific]
    [Display(Order = 40, GroupName = TabGroupNames.Content)]
    [UIHint(UIHint.QBankMedia)]
    public virtual ContentReference AuthorImage { get; set; }
    
    [CultureSpecific]
    [Display(Order = 50, GroupName = TabGroupNames.Content)]
    public virtual string AuthorImageAltText { get; set; }
    
    [CultureSpecific]
    [Display(Order = 60, GroupName = TabGroupNames.Content)]
    [UIHint(UIHint.QBankMedia)]
    public virtual ContentReference BackgroundImage { get; set; }

    [CultureSpecific]
    [Display(Order = 70, GroupName = TabGroupNames.Content)]
    public virtual bool EnableIdleMotion { get; set; }
    
    [JsonIgnore]
    [CultureSpecific]
    [Display(Order = 80, GroupName = TabGroupNames.Content)]
    [UIHint("KalturaIdPicker")]
    public virtual string VideoEntry { get; set; }

    [JsonIgnore]
    [UIHint(QbankHint.QBankMedia)]
    [CultureSpecific]
    [Display(Order = 90, GroupName = TabGroupNames.Content)]
    public virtual ContentReference QBankMediaFile { get; set; }
    
    #region Hidden properties

    /// <summary>
    /// Gets or sets the QBank's Kaltura video id (retrieve from a video/audio file picked from QBank through QBank metadata).
    /// </summary>
    /// <value>
    /// The QBank's Kaltura video id.
    /// </value>
    [CultureSpecific]
    [ScaffoldColumn(false)]
    [NotShowInTranslationView]
    public virtual string QBankKalturaId { get; set; }

    /// <summary>
    /// Get and sets the Kaltura media information in JSON format.
    /// </summary>
    [CultureSpecific]
    [ScaffoldColumn(false)]
    [NotShowInTranslationView]
    public virtual string KalturaMediaInformation { get; set; }

    #endregion
    
    public string GetKalturaId()
    {
        return VideoEntry;
    }
}