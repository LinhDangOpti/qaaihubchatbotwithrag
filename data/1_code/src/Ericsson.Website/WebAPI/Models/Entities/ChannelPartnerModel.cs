using System.Collections.Generic;

namespace Ericsson.Website.WebApi.Models.Entities
{
    public class ChannelPartnerModel : WebApiModel
    {
        public IList<ChannelPartnerItem> ChannelPartnerList { get; set; }

        public IList<DropDownModel> LocationList { get; set; }
    }


    public class ChannelPartnerItem
    {
        public string Location { get; set; }

        public string Name { get; set; }

        public string Url { get; set; }

        public string Products { get; set; }
    }
}