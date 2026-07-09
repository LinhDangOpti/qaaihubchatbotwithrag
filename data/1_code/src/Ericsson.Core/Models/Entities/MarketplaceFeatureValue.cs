using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("MarketplaceFeatureValue", Schema = Schemas.Eri)]
    public class MarketplaceFeatureValue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MarketplaceFeatureId { get; set; }

        public MarketplaceFeature MarketplaceFeature { get; set; }

        public string Value { get; set; }

        [NotMapped]
        public int NumberOfProducts { get; set; }
    }
}