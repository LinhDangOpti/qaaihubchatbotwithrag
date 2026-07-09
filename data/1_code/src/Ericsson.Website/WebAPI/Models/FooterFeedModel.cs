using System.Collections.Generic;
using Ericsson.Website.WebApi.Models.Entities;

namespace Ericsson.Website.WebApi.Models
{
    public class FooterFeedModel
    {
        public string FirstColumnTitle { get; set; }
        public IList<LinkItemModel> FirstColumnLinks { get; set; }

        public string SecondColumnTitle { get; set; }
        public IList<LinkItemModel> SecondColumnLinks { get; set; }

        public string ThirdColumnTitle { get; set; }
        public IList<LinkItemModel> ThirdColumnLinks { get; set; }

        public string FourthColumnTitle { get; set; }
        public string FourthColumnLinks { get; set; }

        public LinkItemModel FacebookLink { get; set; }
        public LinkItemModel TwitterLink { get; set; }
        public LinkItemModel LinkedinLink { get; set; }
        public string BottomText { get; set; }
    }
}