using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Models.EpiFinds;

public class RelatedContentDetail
{
   public double? Score { get; set; }
   
   public PublicContentPage ContentPage { get; set; }
}