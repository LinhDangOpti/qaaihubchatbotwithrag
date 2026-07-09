using Ericsson.Core.Services.Search.GenericSearch.Models;
using System;
using EPiServer.AddOns.Helpers;
using EPiServer.Core;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Blocks.GenericSearch
{
    /// <summary>
    /// Generic search item detail
    /// </summary>
    public class GenericSearchItem : BaseSearchDetailItem
    {
        /// <summary>
        /// Heading which getting directly from find index
        /// </summary>
        [JsonIgnore]
        public string HeadingFromFind { get; set; }
        
        /// <summary>
        /// Is master language
        /// </summary>
        [JsonIgnore]
        public bool IsMasterLanguage { get; set; }
        
        /// <summary>
        /// Language of search item
        /// </summary>
        [JsonIgnore]
        public string Language { get; set; }
        
        /// <summary>
        /// Actually heading of content
        /// </summary>
        public string Heading { get; set; }
        
        /// <summary>
        /// Content page name
        /// </summary>
        [JsonIgnore]
        public string Name { get; set; }
        
        /// <summary>
        /// Content page type id
        /// </summary>
        [JsonIgnore]
        public int TypeId { get; set; }
        
        /// <summary>
        /// Content page url
        /// </summary>
        public string Url
        {
            get
            {
                try
                {
                    _url ??= Id > 0 ? new ContentReference(Id).GetPublicUrl(language: Language) ?? string.Empty : string.Empty;
                }
                catch (Exception)
                {
                    _url = string.Empty;
                }

                return _url;
            }
        }

        private string _url;
        
        /// <summary>
        /// Content page id
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// Content Published date
        /// </summary>
        public DateTime? PublishDate { get; set; }

        /// <summary>
        /// Boost score of find - based on filter criteria
        /// </summary>
        //[JsonIgnore]
        public override double? Score { get; set; }
    }
}
