    using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Pages.PodcastPageComponents;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankHint=Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Podcast", GUID = "A4D1F48A-5774-4FE7-BFA1-F090A274630E",
        Description = "",
        Order = 32,
        GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "podcast-page.jpg")]
    public class PodcastPage : AuthorRelatedPage, IHasQBankKalturaPicker, ICustomBreadcrumbRendering, IShareLinksPage
    {
        #region Content Tab
        
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [UIHint("KalturaIdPicker")]
        [Display(Name = "Kaltura audio id", Description = "NOTE! To display a Kaltura audio, it must be approved for external use in Kaltura. ", GroupName = TabGroupNames.Content, Order = 600)]
        public virtual string AudioId { get; set; }

        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [CultureSpecific]
        [Display(Name = "QBank video / audio file", GroupName = TabGroupNames.Content, Order = 650, Description = "Click and select a video / audio file from QBank. This will override the Kaltura video ID.")]
        public virtual ContentReference QBankMediaFile { get; set; }

        [ReadOnly(true)]
        [CultureSpecific]
        [Display(Name = "Duration", Description = "", Order = 660, GroupName = TabGroupNames.Content)]
        public virtual int AudioDuration { get; set; }

        [ReadOnly(true)]
        [CultureSpecific]
        [Display(Name = "Length", Description = "", Order = 670, GroupName = TabGroupNames.Content)]
        public virtual int AudioLength { get; set; }

        [Display(Name = "Series name", GroupName = TabGroupNames.Content, Order = 700)]
        [AllowedTypes(typeof(TagPage))]
        [PodcastSeriesContainerReference]
        public virtual PageReference SeriesTag { get; set; }

        [CultureSpecific]
        [Display(Name = "Episode number", Description = "", Order = 800, GroupName = TabGroupNames.Content)]
        public virtual int EpisodeNumber { get; set; }

        [Display(Name = "Guests", Order = 800, GroupName = TabGroupNames.Content)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Guest>))]
        public virtual IList<Guest> Guests { get; set; }

        [CultureSpecific]
        [Display(Name = "Links", Description = "", Order = 900, GroupName = TabGroupNames.Content)]
        public virtual LinkItemCollection Links { get; set; }
        public bool HasLinks { get => Links != null && Links.Count > 0; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [GroupingHeader("Listing section")]
        [CultureSpecific]
        [Display(Name = "Listing heading", Order = 920, GroupName = TabGroupNames.Content, Description = "Short alternative heading for listings.")]
        public override string ListHeading
        {
            get
            {
                var heading = this.GetPropertyValue(p => p.ListHeading);

                if (!string.IsNullOrWhiteSpace(heading))
                    return heading;
                else
                {
                    return !string.IsNullOrWhiteSpace(Heading) ? Heading : Name;
                }
            }
            set { this.SetPropertyValue(p => p.ListHeading, value); }
        }

        [GroupingFooter]
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Listing image", Order = 940, GroupName = TabGroupNames.Content, Description = "Displays in listing instead of default image container.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public override ContentReference ListImage { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area - heading", Order = 1000, GroupName = TabGroupNames.Content)]
        public virtual string ContentAreaHeading { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area", Description = "Area for blocks. Allows unlimited number of blocks, but only certain block types.", Order = 1100, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea { get; set; }

        #endregion

        #region Tag Tab

        [Display(Name = "Hosts", Description = "Add one or several contributor pages to display name, preamble and image on page.", Order = 500, GroupName = Global.TabGroupNames.Tags)]
        [AllowedTypes(typeof(ContributorPage))]
        [ContributorContainerReference]
        public override IList<ContentReference> ContributorTags { get; set; }

        #endregion

        #region Hidden Properties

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
            return AudioId;
        }
    }
}