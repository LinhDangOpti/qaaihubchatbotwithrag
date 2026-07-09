using DocumentFormat.OpenXml.Office2013.Excel;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.Marketplace.Models.DataModels;

public class MarketplaceRequestQuoteInput
{
   [JsonProperty("customerEmailId")]
   public string CustomerEmail { get; set; }
   
   [JsonProperty("customerName")]
   public string CustomerName { get; set; }
   
   [JsonProperty("description")]
   public string Description { get; set; }
   
   [JsonProperty("partnerEmail")]
   public string PartnerEmail { get; set; }
   
   [JsonProperty("partnerId")]
   public string PartnerId { get; set; }
   
   [JsonProperty("partnerName")]
   public string PartnerName { get; set; }
   
   [JsonProperty("productId")]
   public string ProductId { get; set; }
}

public class MarketplaceRequestQuoteOutput
{
   [JsonProperty("returnMessage")]
   public string Message { get; set; }
}