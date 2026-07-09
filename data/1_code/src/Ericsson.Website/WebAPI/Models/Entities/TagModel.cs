#nullable enable
using System.Collections.Generic;

namespace Ericsson.Website.WebApi.Models.Entities
{
    /// <summary>
    /// Web API model for tag page
    /// </summary>
    public class TagModel
    {
        public int Id { get; set; }

        public string? Language { get; set; }

        public string? Name { get; set; }

        public string? Url { get; set; }

        public string? LastUpdatedDate { get; set; }

        public List<string>? VisibleToMarket { get; set; }
    }
}