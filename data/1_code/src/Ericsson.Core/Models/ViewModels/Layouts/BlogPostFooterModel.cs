using EPiServer;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    public class BlogPostFooterModel
    {
        public string FooterLeftHeading { get; set; }

        public string FooterLeftText { get; set; }

        public string FooterLeftButtonText { get; set; }

        public Url FooterLeftButtonLink { get; set; }

        public string FooterRightHeading { get; set; }

        public string FooterRightText { get; set; }

        public string FooterRightButtonText { get; set; }

        public Url FooterRightButtonLink { get; set; }

    }
}
