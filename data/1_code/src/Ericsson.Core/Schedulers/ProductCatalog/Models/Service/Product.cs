using System;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    [JsonObject("Category")]
    public class Product
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("heading")]
        public string Heading { get; set; }

        [JsonProperty("preamble")]
        public string Preamble { get; set; }

        [JsonProperty("parentCategories")]
        public List<Product> ParentProducts { get; set; }

        [JsonProperty("subCategories")]
        public List<Product> SubProducts { get; set; }

        [JsonProperty("benefits")]
        public List<Benefit> Benefits { get; set; }

        [JsonProperty("customTabs")]
        public List<CustomTab> CustomTabs { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("eridocs")]
        public List<EriDoc> Documents { get; set; }

        [JsonProperty("highlights")]
        public List<Highlight> Highlights { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("imageAltText")]
        public string ImageAltText { get; set; }

        [JsonProperty("links")]
        public List<Link> Links { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("thumbnailAltText")]
        public string ThumbnailAltText { get; set; }

        [JsonProperty("creationtime")]
        public string CreationTime { get; set; }

        [JsonProperty("keywords")]
        public List<string> Keywords { get; set; }

        [JsonProperty("categoryTags")]
        public List<int> CategoryTags { get; set; }

        [JsonProperty("metaDescription")]
        public string MetaDescription { get; set; }

        [JsonProperty("browserTitle")]
        public string BrowserTitle { get; set; }

        [JsonProperty("erkPlayId")]
        public ErkPlayId ErkPlay { get; set; }

        [JsonProperty("createdTime")]
        public DateTime CreatedTime { get; set; }

        [JsonProperty("modifiedTime")]
        public DateTime ModifiedTime { get; set; }

        [JsonProperty("classification")]
        public string Classification { get; set; }
    }
}
