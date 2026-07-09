using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Properties.CountrySelector;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Channel partner", GUID = "4DD3B53F-1D2D-41F4-BA2D-7B18D53597E2",
        Description = "A page for channel partners.",
        Order = 5,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "channel-partner-page.jpg")]
    public class ChannelPartnerPage : PublicContentPage
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 10, Description = "Channel partner name")]
        public virtual string ChannelPartnerName { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Industry", GroupName = TabGroupNames.Content, Order = 20)]
        public virtual string Industry { get; set; }

        [CultureSpecific]
        [Display(Name = "Location", GroupName = TabGroupNames.Content, Order = 300)]
        [UIHint("FloatingString")]
        [AutoSuggestSelection(typeof(CountrySelectionQuery), AllowCustomValues = false)]
        public virtual string Location { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Geographical focus", GroupName = TabGroupNames.Content, Order = 400)]
        public virtual string GeographicalFocus { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Founded (year)", GroupName = TabGroupNames.Content, Order = 500)]
        public virtual string Founded { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Headquarters", GroupName = TabGroupNames.Content, Order = 600)]
        public virtual string Headquarters { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "CEO", GroupName = TabGroupNames.Content, Order = 700)]
        public virtual string CEO { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [EmailAddress]
        [Display(Name = "Contact e-mail", GroupName = TabGroupNames.Content, Order = 800)]
        public virtual string ContactEmail { get; set; }

        [CultureSpecific]
        [Display(Name = "Website (external URL)", GroupName = TabGroupNames.Content, Order = 900)]
        public virtual Url Website { get; set; }

        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        [Display(Name = "Description", GroupName = TabGroupNames.Content, Order = 1000)]
        public virtual string Description { get; set; }

        [CultureSpecific]
        [AllowedTypes(typeof(SystemTagPage))]
        [ProductAreaContainerReference]
        [Display(Name = "Product areas", GroupName = TabGroupNames.Content, Order = 1100, Description = "Area for product areas. Drag-and-drop to add items.")]
        public virtual IList<ContentReference> ProductAreaList { get; set; }

        [Ignore]
        public List<string> ProductAreaStringList
        {
            get
            {
                var result = new List<string>();
                var repository = ServiceLocator.Current.GetInstance<IContentRepository>();

                if (ProductAreaList?.Any() != true)
                {
                    return result;
                }
                foreach (var item in ProductAreaList)
                {
                    if (repository.TryGetPublishedContent(item, out SystemTagPage content))
                    {
                        result.Add(content.Name);
                    }
                }
                return result;
            }
        }

        #region Hidden properties

        [ScaffoldColumn(false)]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override bool IndexingDisabled { get; set; }

        #endregion

        #region Layout

        [Display(Name = "Show left Menu", GroupName = TabGroupNames.Layout, Order = 100)]
        [ScaffoldColumn(true)]
        public override bool ShowLeftMenu
        {
            get
            {
                var showLeftMenu = this.GetPropertyValue(p => p.ShowLeftMenu);
                return showLeftMenu;
            }
            set { this.SetPropertyValue(p => p.ShowLeftMenu, value); }
        }

        #endregion

        #region hidden properties

        /// <summary>
        /// Gets the heading. The property is overridden to hide it from editor.
        /// This property is inherited from base to fallback to page name.
        /// </summary>
        /// <value>
        /// The heading.
        /// </value>
        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        [ScaffoldColumn(false)]
        public override string SearchEngineVisibility { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
            VisibleInMenu = false;
        }
    }
}