using EPiServer.Core;
using Ericsson.Core.Models.ViewModels.Links;
using System;
using System.Collections.Generic;
namespace Ericsson.Core.Models.ViewModels.Pages.MwcPages
{
    public class MwcPageHeroModel
    {
        public string EyebrowHeading { get; set; }
        public XhtmlString Heading { get; set; }
        public string Preamble { get; set; }
        public IEnumerable<CrumbLinkModel> BreadcrumbLinks { get; set; }
        public List<Tuple<string, string, bool>> OtherLanguages { get; set; }
        public ContentArea SubMenuArea { get; set; }
    }
}