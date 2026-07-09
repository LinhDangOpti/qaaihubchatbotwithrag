using System.Linq;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.WebApi.Models;
using Ericsson.Website.Extensions;

namespace Ericsson.Website.WebAPI.Extensions
{
    public static class CacheKeyBuilderExtension
    {
        public static string GetCommonCacheKey(this BaseListingQuery query)
        {
            return $"queryText:{query.Query}_pageSize:{query.PageSize}_pageNum:{query.PageNum}_language:{ContentLanguage.PreferredCulture.Name}";
        }
        public static string GetLocationKey(this ILocationFilter locationFilter, bool autoDetectLocation = true)
        {
            var globalizationService = ServiceLocator.Current.GetInstance<IGlobalizationService>();
            locationFilter.LocIds = locationFilter.Locs.ParseIdList().OrderByDescending(m => m).ToList();
            if (autoDetectLocation)
            {
                globalizationService.PopulateAutoLocationIfNeeded(locationFilter.LocIds, locationFilter.UserMarket);
            }
            return $"_locs:{FindQueryExtension.BuildKeyFromList(locationFilter.LocIds)}";
        }
    }
}
