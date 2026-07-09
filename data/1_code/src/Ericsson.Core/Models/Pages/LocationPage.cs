using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Location", GUID = "6F8C305B-D037-4F69-8C65-D81C9CC7F801", Description = "A page for location",
        Order = 10,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "location-icon.png")]
    [EricssonAvailableContent(Excludes = new[] { typeof(IHeroSectionItem) })]
    public class LocationPage : PublicContentPage, IHasHeroSection, IShareLinksPage
    {
        #region Content tab

        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = TabGroupNames.HeroSection, Order = 10)]
        [AllowedTypes(typeof(SimpleHeroBlock), typeof(SmallHeroBlock), RestrictedTypes = new[] { typeof(BigHeroBlock) })]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea HeroSection { get; set; }

        [CultureSpecific]
        [Display(Name = "Offices", Order = 1600, GroupName = TabGroupNames.Content)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Office>))]
        public virtual IList<Office> Offices { get; set; }

        #endregion

        #region Content Areas

        [Display(Name = "Content area heading 1", GroupName = TabGroupNames.Content, Order = 300)]
        [CultureSpecific]
        public virtual string ContentArea1Heading { get; set; }

        [Display(Name = "Content area 1", Description = "", GroupName = TabGroupNames.Content, Order = 400)]
        [CultureSpecific]
        public virtual ContentArea ContentArea1 { get; set; }

        [Display(Name = "Content area heading 2", GroupName = TabGroupNames.Content, Order = 500)]
        [CultureSpecific]
        public virtual string ContentArea2Heading { get; set; }

        [Display(Name = "Content area 2", GroupName = TabGroupNames.Content, Order = 600)]
        [CultureSpecific]
        public virtual ContentArea ContentArea2 { get; set; }

        [Display(Name = "Content area heading 3", GroupName = TabGroupNames.Content, Order = 700)]
        [CultureSpecific]
        public virtual string ContentArea3Heading { get; set; }

        [Display(Name = "Content area 3", GroupName = TabGroupNames.Content, Order = 800)]
        [CultureSpecific]
        public virtual ContentArea ContentArea3 { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 900)]
        [CultureSpecific]
        public virtual string ContentArea4Heading { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 1000)]
        [CultureSpecific]
        public virtual ContentArea ContentArea4 { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 1100)]
        [CultureSpecific]
        public virtual string ContentArea5Heading { get; set; }

        [GroupingFooter]
        [Display(Name = "Content area 5", GroupName = TabGroupNames.Content, Order = 1200)]
        [CultureSpecific]
        public virtual ContentArea ContentArea5 { get; set; }

        #endregion

        #region hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }


        #endregion
    }
}