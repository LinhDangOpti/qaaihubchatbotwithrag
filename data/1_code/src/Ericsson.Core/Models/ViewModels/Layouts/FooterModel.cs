using EPiServer.Core;
using EPiServer.SpecializedProperties;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    /// <summary>
    /// This is the model for the site's footer. Properties here should be populated from site settings page's Footer tab.
    /// </summary>
    public class FooterModel
    {
        public string FirstColumnTitle { get; set; }

        public LinkItemCollection FirstColumnLinks { get; set; }

        public string SecondColumnTitle { get; set; }

        public LinkItemCollection SecondColumnLinks { get; set; }

        public string ThirdColumnTitle { get; set; }

        public LinkItemCollection ThirdColumnLinks { get; set; }

        public string FourthColumnTitle { get; set; }

        public ContentArea FourthColumnLinks { get; set; }

        public LinkItem FacebookLink { get; set; }

        public LinkItem TwitterLink { get; set; }

        public LinkItem LinkedinLink { get; set; }

        public XhtmlString BottomText { get; set; }

        public LinkItem ModernSlaveryStatement { get; set; }

        public LinkItem CookieInformation { get; set; }

        public LinkItem LegalInformation { get; set; }

        public string CopyrightText { get; set; }
    }
}
