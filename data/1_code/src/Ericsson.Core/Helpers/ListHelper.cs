using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.VisitorGroups;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.PodcastPageComponents;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Services.Interfaces.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Models.Entities;
using EPiServer.Framework.Localization;
using Microsoft.Graph;

namespace Ericsson.Core.Helpers
{
    /// <summary>This class contains helper methods for List and IEnumerable types.</summary>
    public static class ListHelper
    {
        static readonly ISettingRepository SettingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();
        static readonly ContentLocator ContentLocator = ServiceLocator.Current.GetInstance<ContentLocator>();
        static readonly CacheableVisitorGroupRepository _cacheableVisitorGroupRepository = ServiceLocator.Current.GetInstance<CacheableVisitorGroupRepository>();
        static readonly IUrlResolver UrlResolver = ServiceLocator.Current.GetInstance<IUrlResolver>();

        /// <summary>Splits the list by the size of the chunk.</summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source">The source.</param>
        /// <param name="chunkSize">Size of the chunk.</param>
        /// <returns></returns>
        [Obsolete("Consider using .Chunk method which is available for dotnet 6 and above.")]
        public static IEnumerable<IEnumerable<T>> SplitByChunkSize<T>(this IEnumerable<T> source, int chunkSize)
        {
            var chunk = new List<T>(chunkSize);
            foreach (var item in source)
            {
                chunk.Add(item);
                if (chunk.Count == chunkSize)
                {
                    yield return chunk.ToList();
                    chunk.Clear();
                }
            }

            if (chunk.Count > 0)
            {
                yield return chunk.ToList();
            }
        }

        /// <summary>Splits the list by the number of part.</summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source">The source.</param>
        /// <param name="numberOfPart">The number of part.</param>
        /// <returns></returns>
        public static IEnumerable<IEnumerable<T>> SplitByNumberOfPart<T>(this IEnumerable<T> source, int numberOfPart)
        {
            // Calculate the chunk size with the given number of part
            var chunkSize = Math.Ceiling((decimal) source.Count() / numberOfPart);
            return SplitByChunkSize(source, (int)chunkSize);
        }

        /// <summary>
        /// Return false if a guid in the list is an Akamai non-cacheable visitor groups
        /// </summary>
        public static bool CheckAllAreCacheableVisitorGroup(IEnumerable<string> vgIds)
        {
            if (vgIds == null || !vgIds.Any())
                return true;

            var ids = string.Join(",", vgIds).Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
            var allCacheableVgIds = _cacheableVisitorGroupRepository.GetCacheableVisitorGroupIds().Select(g => g.ToString()).ToList();

            return !ids.Any(t => !allCacheableVgIds.Contains(t));
        }

        public static List<MenuItemModel> ToMenuItemList(this LinkItemCollection linkItemCollection)
        {
            if (linkItemCollection == null || linkItemCollection.Count == 0)
                return null;

            List<MenuItemModel> menuItems = new List<MenuItemModel>();

            foreach (var link in linkItemCollection)
            {
                menuItems.Add(new MenuItemModel
                {
                    Title = link.Text,
                    TargetLink = UrlResolver.GetUrl(new UrlBuilder(link.Href), new UrlResolverArguments { ContextMode = ContextMode.Default }),
                    TargetAttribute = link.Target,
                    RemainingUrl = link.ExtractRemainingPath()
                });
            }

            return menuItems;
        }

        public static List<PodcastAttendeeDataModel> ToPodcastAttendeeList(this IList<ContentReference> contributors)
        {
            if (contributors == null || !contributors.Any())
                return null;

            List<PodcastAttendeeDataModel> attendees = new List<PodcastAttendeeDataModel>();

            var contributorPages = ContentLocator.GetPages<ContributorPage>(contributors);

            foreach (var page in contributorPages)
            {
                attendees.Add(new PodcastAttendeeDataModel
                {
                    Name = page.GetPageListingHeading(),
                    Title = page.Title,
                    Url = page.GetFriendlyUrl(),
                    Image = page.MainImage,
                    ImageAltText = page.AltText,
                    IsHost = true
                });
            }

            return attendees;
        }

        public static List<PodcastAttendeeDataModel> ToPodcastAttendeeList(this IList<Guest> guests)
        {
            if (guests == null || !guests.Any())
                return null;

            List<PodcastAttendeeDataModel> attendees = new List<PodcastAttendeeDataModel>();

            foreach (var guest in guests)
            {
                attendees.Add(new PodcastAttendeeDataModel
                {
                    Name = guest.GuestName,
                    Title = guest.Title,
                    Image = guest.Avatar,
                    ImageAltText = guest.GuestName,
                    Url = null
                });
            }

            return attendees;
        }

        public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> enumerable)
        {
            foreach (var cur in enumerable)
            {
                collection.Add(cur);
            }
        }

        public static IList<MarketplaceFeature> Order(this IList<MarketplaceFeature> features)
        {
            if (features != null && features.Any())
            {
                foreach (var marketplaceFeature in features)
                {
                    if (marketplaceFeature.Name.Equals(MarketplaceProductSpecialFeatureConstant.LTEBandSupport, StringComparison.OrdinalIgnoreCase) ||
                        marketplaceFeature.Name.Equals(MarketplaceProductSpecialFeatureConstant.FiveGBandSupport, StringComparison.OrdinalIgnoreCase))
                    {
                        marketplaceFeature.MarketplaceFeatureValues = marketplaceFeature.MarketplaceFeatureValues
                            .OrderBy(i => int.Parse(Regex.Match(i.Value, @"\d+").Value)).ToList();
                    }

                }
            }

            return features;
        }

        public static IEnumerable<ISelectItem> AddDefaultSelectItem(this IEnumerable<ISelectItem> items)
        {
            if (items != null && items.Any())
            {
                var list = items.ToList();

                list.Insert(0, new SelectItem
                {
                    Text = LocalizationService.Current.GetString("/general/defaultselectitemtext"), 
                    Value = null
                });

                return list;
            }

            return items;
        }

        public static List<Microsoft.Graph.User> ToUserList(this IEnumerable<DirectoryObject> directoryObjects)
        {
            var result = new List<Microsoft.Graph.User>();

            if (directoryObjects != null)
            {
                foreach (var item in directoryObjects)
                {
                    result.Add(new Microsoft.Graph.User
                    {
                        Id = item.Id,
                        DisplayName = item.AdditionalData.FirstOrDefault(i => i.Key.Equals("displayName", StringComparison.InvariantCultureIgnoreCase)).Value.ToString(),
                        JobTitle = item.AdditionalData.FirstOrDefault(i => i.Key.Equals("jobTitle", StringComparison.InvariantCultureIgnoreCase)).Value.ToString(),
                        Mail = item.AdditionalData.FirstOrDefault(i => i.Key.Equals("mail", StringComparison.InvariantCultureIgnoreCase)).Value.ToString()
                    });
                }
            }

            return result;
        }
        
        public static Dictionary<string, List<string>> ToRAppFilterDictionary(this IEnumerable<string> source)
        {
            if(source == null)
                return null;
            
            if(source.Count() == 0)
                return new Dictionary<string, List<string>>();
            
            var dictionary = new Dictionary<string, List<string>>();

            var keyValuePairList = new List<KeyValuePair<string, string>>();
                
            foreach(var filter in source)
            {
                var filterNameAndValue = filter.Split(":");
                    
                keyValuePairList.Add(new KeyValuePair<string, string>(filterNameAndValue[0], filterNameAndValue[1]));
            }
                
            var groupedFilters = keyValuePairList.GroupBy(x => x.Key);
                
            foreach (var group in groupedFilters)
            {
                dictionary.Add(group.Key, group.Select(x => x.Value).ToList());
            }

            return dictionary;
        }

        public static Dictionary<string, List<string>> ToRAppFilterDictionary(
            this IEnumerable<KeyValuePair<string, string>> source)
        {
            if (source == null)
                return null;
            
            if (source.Count() == 0)
                return new Dictionary<string, List<string>>();
            
            var dictionary = new Dictionary<string, List<string>>();
            
            var groupedFilters = source.GroupBy(x => x.Key);
            
            foreach (var group in groupedFilters)
            {
                dictionary.Add(group.Key, group.Select(x => x.Value).ToList());
            }
            
            return dictionary;
        }
    }

}
