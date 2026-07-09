using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("MarketplaceProductFeatureValue", Schema = Schemas.Eri)]
    public class MarketplaceProductFeatureValue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ProductPageId { get; set; }

        [ForeignKey("MarketplaceFeatureValue")]
        public int MarketplaceFeatureValueId { get; set; }

        public MarketplaceFeatureValue MarketplaceFeatureValue { get; set; }

        [NotMapped]
        public ICollection<MarketplaceFeatureValue> MarketplaceFeatureValues { get; set; }
    }
}