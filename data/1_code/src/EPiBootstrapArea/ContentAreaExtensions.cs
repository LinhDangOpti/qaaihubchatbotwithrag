using EPiServer.Core;
using EPiServer.Personalization.VisitorGroups;
using EPiServer.ServiceLocation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPiBootstrapArea
{
    public static class ContentAreaExtensions
    {

        /// <summary>
        /// Gets the <see cref="T:EPiServer.Core.ContentAreaItem" />s filtered by publish status, permissions and personalization.
        /// </summary>
        public static IEnumerable<ContentAreaItem> ExternalReviewFilteredItems(this ContentArea contentArea)
        {
            var items = contentArea.Items;
            if (items == null)
                return contentArea.Items;

            var processedGroups = new List<string>();
            var filteredItems = new List<ContentAreaItem>();

            foreach (var item in items)
            {
                // If item is not personalized, always display it
                if (string.IsNullOrWhiteSpace(item.ContentGroup))
                {
                    filteredItems.Add(item);
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(item.ContentGroup))
                {
                    if (!processedGroups.Contains(item.ContentGroup))
                    {
                        // Find all content area items in the personalized group.
                        var group = items.Where(t => string.Equals(t.ContentGroup, item.ContentGroup));
                        
                        // Locate the items which has allowed roles in the group
                        var specificItems = group.Where(t => t.AllowedRoles != null);

                        // Locate item for everyone else in the group (if the group has one)
                        var everyoneItem = group.FirstOrDefault(t => t.AllowedRoles == null);

                        // flag to indicate if user matching any visitor group
                        var userMatchAnyVg = false;

                        // Find the first item that match user's visitor group.
                        foreach (var specific in specificItems)
                        {
                            if (IsUserInVisitorGroups(specific.AllowedRoles))
                            {
                                filteredItems.Add(specific);
                                userMatchAnyVg = true;
                                break;
                            }
                        }

                        // If user doesn't match any VG, add the everyone Item if it has one.
                        if (!userMatchAnyVg && everyoneItem != null)
                        {
                            filteredItems.Add(everyoneItem);
                        }

                        processedGroups.Add(item.ContentGroup);
                    }
                }
            }

            return filteredItems;
        }

        public static bool IsNullOrEmpty(this ContentArea contentArea)
        {
            return contentArea?.Items == null || !contentArea.Items.Any();
        }
        
        private static bool IsUserInVisitorGroups(IEnumerable<string> visitorGroups)
        {
            var visitorGroupRepository = ServiceLocator.Current.GetInstance<IVisitorGroupRepository>();
            var visitorGroupRoleRepository = ServiceLocator.Current.GetInstance<IVisitorGroupRoleRepository>();
            var httpContextAccessor = ServiceLocator.Current.GetInstance<IHttpContextAccessor>();

            if (httpContextAccessor.HttpContext != null)
            {

                foreach (var groupId in visitorGroups)
                {
                    try
                    {
                        var guidId = new Guid(groupId);
                        var visitorGroup = visitorGroupRepository.Load(guidId);
                        if (visitorGroup != null)
                        {
                            var principal = httpContextAccessor.HttpContext.User;
                            if (visitorGroupRoleRepository.TryGetRole(visitorGroup.Name,
                                    out var virtualRoleProvider)
                                && virtualRoleProvider.IsMatch(principal, httpContextAccessor.HttpContext))
                                return true;
                        }
                    }
                    catch (FormatException)
                    {
                        // Handle format exception for Guid string
                    }
                }
            }

            return false;
        }
    }
}
