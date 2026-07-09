using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Market tag", GUID = "5a74af7e-2c8e-4688-86f2-85b2009ebad5",
        Description = " ",
        Order = 30,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "market-tag-page.jpg")]
    public class MarketTagPage : SitePageData
    {
        [CultureSpecific]
        [Display(Name = "Market Name", Description = "Name of this Market", Order = 100, GroupName = TabGroupNames.Content)]
        [Required]
        public virtual string MarketName { get; set; }

        [Display(Name = "Market Identifier ", Description = "Unique market identifier", Order = 200, GroupName = TabGroupNames.Content)]
        public virtual string MarketIdentifier { get; set; }

        [Display(Name = "URL Prefix", Description = "URL Prefix for this Market", Order = 300, GroupName = TabGroupNames.Content)]
        public virtual string UrlPrefix { get; set; }

        [Display(Name = "Location Page", Description = "Location page of the market (displayed as a link in globalization dialog)", Order = 350, GroupName = TabGroupNames.Content)]
        public virtual PageReference LocationPage { get; set; }

        [Display(Name = "Site links", Description = "Links to the sites specified for the market (eg: Canadian site)", Order = 375, GroupName = TabGroupNames.Content)]
        public virtual LinkItemCollection SiteLinks { get; set; }

        [CultureSpecific]
        [Display(Name = "Address ", Description = "Address ", Order = 400, GroupName = TabGroupNames.Content)]
        public virtual string Address { get; set; }

        [CultureSpecific]
        [Display(Name = "EmailId ", Description = "EmailId ", Order = 500, GroupName = TabGroupNames.Content)]
        public virtual string EmailId { get; set; }

        [CultureSpecific]
        [Display(Name = "PhoneNumber ", Description = "PhoneNumber  of this Market ", Order = 600, GroupName = TabGroupNames.Content)]
        public virtual string PhoneNumber { get; set; }

        [Display(Name = "Two characters market identifier", Description = "Two characters market identifier for this market (ex: AU, ES, BR). Used for meta hreflang links.", Order = 700, GroupName = TabGroupNames.Content)]
        public virtual string LanguageCode { get; set; }

        [Display(Name = "Title of Additional Link ",
        Description = "Title of Additional Link in Legal Section in Footer for this site.",
        GroupName = TabGroupNames.Content,
        Order = 800)]
        public virtual string TitleMarketAdditionalLinkInLegalSection { get; set; }

        [Display(Name = "Additional Link ",
        Description = " Additional Link in Legal Section in Footer for this site.",
        GroupName = TabGroupNames.Content,
        Order = 900)]
        public virtual Url MarketAdditionalLinkInLegalSection { get; set; }

        [Display(Name = "Contact information link", Description = "Add Contact E.g. http://ericsson.com/careers for this market.", Order = 1000, GroupName = TabGroupNames.Content)]
        [BackingType(typeof(PropertyUrl))]
        public virtual Url ContactLink { get; set; }

        [Display(Name = "Contact information link text", Description = "E.g. Ericsson Careers", Order = 1100)]
        public virtual string ContactLinkText { get; set; }

        [ScaffoldColumn(false)]
        public override bool IncludeFeedbackToPage { get; set; }

        // NOTE: this page is intended not rendered to the visitor, and neither has its temnplate/controller
        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            VisibleInMenu = false;
            IndexingDisabled = true;
        }

        public class Comparer : IEqualityComparer<MarketTagPage>
        {
            public bool Equals(MarketTagPage x, MarketTagPage y)
            {
                return x.MarketIdentifier == y.MarketIdentifier
                    && x.UrlPrefix == y.UrlPrefix
                    && x.MarketName == y.MarketName;
            }

            public int GetHashCode(MarketTagPage obj)
            {
                var hash = 31;
                hash = hash * 486187739 + (obj.MarketIdentifier ?? "").GetHashCode();
                hash = hash * 486187739 + (obj.UrlPrefix ?? "").GetHashCode();
                hash = hash * 486187739 + (obj.MarketName ?? "").GetHashCode();
                return hash;
            }
        }

    }
}