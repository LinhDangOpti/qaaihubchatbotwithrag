using System.Globalization;

namespace Ericsson.Core.Models.ViewModels.Entities
{
    public class CacheToBePurgedAddModel
    {
        public string ContentUrl { get; set; }
        public int? ContentId { get; set; }
        public CultureInfo CultureInfo { get; set; }

        /// <summary>
        /// Tags are separated by '|'.
        /// </summary>
        public string Tags { get; set; }
    }
}