using EPiServer;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Pages.SearchPageComponents;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [SiteContentType(DisplayName = "Search", GUID = "153ae559-c601-422c-bdf6-ef1e9bd8c64a",
        Description = "Provides on-site searching function",
        Order = 35,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "search-page.jpg")]
    public class DefaultSearchPage : SearchPageBase
    {
        [Display(Name = "Global Search Url", Description = "Link to Global search page.",
            GroupName = TabGroupNames.Settings, Order = 180)]
        public virtual Url GlobalSearchUrl { get; set; }

        [Display(Name = "Search Sources", Description = "The options for source filter on search page.", GroupName = TabGroupNames.Settings, Order = 200)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Option>))]
        public virtual IList<Option> Sources { get; set; }
        
        [Display(GroupName = TabGroupNames.Settings, Order = 210)]
        [SelectOne(SelectionFactoryType = typeof(MatchTypeSelectionFactory))]
        public virtual string MatchType { get; set; }

        #region Hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override IList<ContentReference> MarketVisible { get; set; }

        [ScaffoldColumn(false)]
        public override PageReference ContentTypeTag { get; set; }

        [ScaffoldColumn(false)]
        public override IList<ContentReference> ContentTags { get; set; }

        [ScaffoldColumn(false)]
        public override IEnumerable<string> HashTags { get; set; }

        [ScaffoldColumn(false)]
        public override IList<ContentReference> InternalTags { get; set; }

        #endregion
    }

    public abstract class SearchPageBase : PublicContentPage
    {
        [Display(Name = "Search provider", GroupName = TabGroupNames.Settings, Order = 120)]
        [Required]
        [SelectOne(SelectionFactoryType = typeof(SearchProviderFactory))]
        public virtual string SearchProvider { get; set; }

        [Display(Name = "Paging size", GroupName = TabGroupNames.Settings, Order = 140)]
        [Range(5, 100, ErrorMessage = "Paging size must in range of [5, 100]")]
        public virtual int PageSize { get; set; }

        [Display(Name = "Scroll size", GroupName = TabGroupNames.Settings, Order = 160)]
        public virtual int ScrollSize { get; set; }

        [ScaffoldColumn(false)]
        public override bool IndexingDisabled
        {
            get => true;
            set { }
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            IndexingDisabled = true;
            PageSize = 10;
            ScrollSize = 10;
        }
    }
}