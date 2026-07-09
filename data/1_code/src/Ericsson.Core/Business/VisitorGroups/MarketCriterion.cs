using EPiServer.Personalization.VisitorGroups;
using Ericsson.Core.Models.Dds.VisitorGroups;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Principal;

namespace Ericsson.Core.Business.VisitorGroups
{
    /// <summary>
    /// Custom visitor group criterion for personalization.
    /// </summary>
    /// <seealso cref="MarketModel" />
    [VisitorGroupCriterion(Category = "Market Criteria", DisplayName = "Market",
        Description = "Criterion that check if the current user is from a specified market")]
    public class MarketCriterion : CriterionBase<MarketModel>, ICdnCacheable
    {
        public override bool IsMatch(IPrincipal principal, HttpContext httpContext)
        {
            if (!string.IsNullOrEmpty(Model.MarketId))
            {
                if (int.TryParse(Model.MarketId, out var marketId))
                {
                    var globalizationService = httpContext.RequestServices.GetService<IGlobalizationService>();
                    return globalizationService != null && globalizationService.IsUserInMarket(httpContext, marketId);
                }
            }

            return false;
        }
    }
}
