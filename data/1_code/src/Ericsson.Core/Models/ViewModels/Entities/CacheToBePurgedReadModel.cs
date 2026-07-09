using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.Entities
{
    public class CacheToBePurgedReadModel
    {
        public int? ContentId { get; set; }
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Might be relative or absolute url.
        /// </summary>
        public string ContentUrl { get; set; }
        public long Id { get; set; }
        public string CultureInfoName { get; set; }
        public HashSet<string> Tags { get; set; }
        public CacheToBePurgedReadModel()
        {
            Tags = new HashSet<string>();
        }
    }
}