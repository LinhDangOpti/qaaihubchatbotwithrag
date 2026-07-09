using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Pages.MiniContentJourneyPageComponents;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Mini Content Journey", GUID = "273d8e8d-4c52-2541-f34e-9fccf2364ca1",
        Description = "Used to add a mini content journey to the site.",
        Order = 27,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "mini-content-journey-page.jpg")]
    public class MiniContentJourneyPage : PublicContentPage
    {

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 100)]
        public virtual string Title { get; set; }

        [CultureSpecific]
        [Display(Name = "Contents", Order = 300, GroupName = TabGroupNames.Content)]
        [EditorDescriptor(EditorDescriptorType = typeof(CustomCollectionEditorDescriptor<MiniContentCard>))]
        public virtual IList<MiniContentCard> Contents { get; set; }

        [CultureSpecific]
        [Display(Name = "Contact us Url", Description = "Contact us link on the left pane.",
            GroupName = TabGroupNames.Content, Order = 400)]
        public virtual Url ContactUsUrl { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 500)]
        [StringLength(35)]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        public virtual string ContactUsText { get; set; }

        #region Hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
        }
    }
}