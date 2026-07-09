using System.Collections.Generic;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;

namespace Ericsson.Core.Services.Interfaces
{
    public interface IMarketplaceBadgeService
    {
        Dictionary<string, BadgeViewModel> GetAllBadges();
        List<BadgeViewModel> GetBadgesByIds(IEnumerable<string> badgeIds);

        /// <summary>
        /// Total = number of badges + weight
        /// </summary>
        /// <param name="badgeIds"></param>
        /// <returns></returns>
        int CalculateTotalWeight(IEnumerable<string> badgeIds);
    }
}