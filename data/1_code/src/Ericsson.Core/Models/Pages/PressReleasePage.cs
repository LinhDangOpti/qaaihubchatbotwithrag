using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Press release", GUID = "fee3e5ce-d47b-49ed-9d5e-9877f3c28445", Description = " ",
        Order = 35,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class PressReleasePage : NewsItemBasePage, IShareLinksPage
    {
        #region Content tab
        
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        [UIHint(CustomTinyMceNoClassEditorDescriptor.CustomTinyNoClassHint)]
        public override XhtmlString MainBody { get; set; }

        [JsonIgnore]
        [CultureSpecific]
        [Display(Name = "Related files", Order = 400, GroupName = TabGroupNames.Content, Description = "Attached files from import display as links.")]
        public virtual LinkItemCollection Files { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Order = 410, GroupName = TabGroupNames.Content, Description = "Attached files from import display as images: 1st as main image.")]
        [AllowedTypes(typeof(ImageFile), typeof(QBankMedia))]
        public virtual IEnumerable<ContentReference> Images { get; set; }

        #endregion

        #region Migrated data tab

        [CultureSpecific]
        [Editable(false)]
        [Display(Order = 100, GroupName = TabGroupNames.ImportData)]
        public virtual string GUID { get; set; }

        [CultureSpecific]
        [Editable(false)]
        [Display(Order = 200, GroupName = TabGroupNames.ImportData)]
        public virtual string HuginDetailUrl { get; set; }

        [Editable(false)]
        [Display(Order = 300, GroupName = TabGroupNames.ImportData)]
        public virtual string IsRegulatory { get; set; }

        [Editable(false)]
        [Display(Order = 400, GroupName = TabGroupNames.ImportData)]
        public virtual string LangCommonId { get; set; }

        [CultureSpecific]
        [Editable(false)]
        [Display(Order = 500, GroupName = TabGroupNames.ImportData)]
        public virtual string FlastmodeDate { get; set; }

        [CultureSpecific]
        [Editable(false)]
        [Display(Order = 600, GroupName = TabGroupNames.ImportData)]
        public virtual string PRLastChangedDate { get; set; }

        [CultureSpecific]
        [Editable(false)]
        [ScaffoldColumn(false)]
        [Display(Order = 700, GroupName = TabGroupNames.ImportData)]
        public virtual string HuginJointId { get; set; }

        // This for holding old data (for migrating from previous version)
        // <links><a href="//mb.cision.com/Public/15448/2342812/9cb9ffc454008216_org.jpg" title="Subscriber in Tokyo">Subscriber in Tokyo</a>​<a href = "//mb.cision.com/Public/15448/2342812/94dd192fc4671de7_org.jpg" title="Tokyo tower">Tokyo tower</a></links>​
        // This will be cleared after successfully migrated to the above Images property
        [CultureSpecific]
        [Searchable(false)]
        [Editable(false)]
        [ScaffoldColumn(false)]
        [Display(Description = "The old Images data.", GroupName = TabGroupNames.ImportData)]
        public virtual LinkItemCollection OldImageLinks { get; set; }

        #endregion

        #region hidden Properties

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        #endregion
    }
}