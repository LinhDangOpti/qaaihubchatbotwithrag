using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels
{
    public class PageDetailModel : ContentBaseModel
    {
        public bool IsRelatedPage { get; set; }

        [JsonIgnore] 
        public bool IsEnable { get; set; } = true;

        [JsonIgnore]
        public string CmsViewLink { get; set; }

        [JsonIgnore]
        public string OrderString { get; set; }
        
        public bool IsPage { get; set; }
    }

    public class ContentBaseModel
    {
        [JsonIgnore]
        public string ContentIdentify => $"{ContentLinkId}_{Language}";

        public string ContentLinkId { get; set; }

        [JsonIgnore]
        public string EditUrl { get; set; }

        public bool IsNew { get; set; }

        public string PageName { get; set; }

        public string Language { get; set; }

        public string CurrentMetadata { get; set; }

        public string GetJsonDetail()
        {
            return JsonConvert.SerializeObject(this, new JsonSerializerSettings()
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            });
        }

        public override string ToString()
        {
            return $"{PageName} ({Language})";
        }
    }
}
