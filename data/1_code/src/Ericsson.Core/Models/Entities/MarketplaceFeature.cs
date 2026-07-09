using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("MarketplaceFeature", Schema = Schemas.Eri)]
    public class MarketplaceFeature
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Name { get; set; }

        public int Order { get; set; }

        public string InactiveCategories { get; set; }

        public string DisplayOption { get; set; }

        public string DisplayName { get; set; }

        [NotMapped]
        public ICollection<MarketplaceFeatureValue> MarketplaceFeatureValues { get; set; }
    }
}