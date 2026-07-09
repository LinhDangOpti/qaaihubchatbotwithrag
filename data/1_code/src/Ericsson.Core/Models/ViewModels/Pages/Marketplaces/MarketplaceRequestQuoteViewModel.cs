using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.ViewModels.Pages.Marketplaces
{
    public class MarketplaceRequestQuoteViewModel
    {
        [Required]
        public string ProductName { get; set; }

        [Required]
        public string ProductId { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string CustomerEmail { get; set; }

        [Required]
        public string CustomerConfirmEmail { get; set; }

        [Required]
        public string Quotation { get; set; }
    }
}