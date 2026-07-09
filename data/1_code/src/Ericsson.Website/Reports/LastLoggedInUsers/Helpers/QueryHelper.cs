using EPiServer.Cms.UI.AspNetIdentity;
using EPiServer.ServiceLocation;
using Ericsson.Website.Reports.LastLoggedInUsers.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Website.Reports.LastLoggedInUsers.Helpers
{
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient)]
    public class QueryHelper
    {

        private readonly ServiceAccessor<ApplicationUserManager<ApplicationUser>> _userManager;

        /// <summary>
        /// Main constructor
        /// </summary>
        public QueryHelper(ServiceAccessor<ApplicationUserManager<ApplicationUser>> userManager)
        {
            _userManager = userManager;
        }

        /// <summary>
        /// Find users by query (name or email), last logged-in start date and end date
        /// </summary>
        /// <param name="query">The query itself, can be name or email</param>
        /// <param name="sortingBy"></param>
        /// <param name="startDate">Last logged-in start date</param>
        /// <param name="endDate">Last logged-in end date</param>
        /// <param name="pageIndex">Current page, should be zero-base</param>
        /// <param name="pageSize">Page size</param>
        /// <returns></returns>
        public async Task<(List<EFAspNetUsers> aspNetUsers, int totalRecords)> FindUsersByQuery(string query, string sortingBy, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize)
        {
            var aspNetUsersContext = await GetAllMembershipUsersByQuery(query, sortingBy, startDate, endDate, pageIndex, pageSize);

            return aspNetUsersContext;

        }

        #region Private methods

        /// <summary>
        /// Get all AspNetUsers users by query
        /// </summary>
        /// <param name="query">The query, can be name or email</param>
        /// <param name="sortingBy"></param>
        /// <param name="startDate">The last logged-in start date</param>
        /// <param name="endDate">The last logged-in end date</param>
        /// <param name="pageIndex">Current page, should be zero-base</param>
        /// <param name="pageSize">Page size</param>
        /// <returns></returns>
        private async Task<(List<EFAspNetUsers> aspNetUsers, int totalRecords)> GetAllMembershipUsersByQuery(string query, string sortingBy, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize)
        {
            var userManager = _userManager();

            var command = userManager.Users;

            if (!string.IsNullOrEmpty(query))
            {
                command = command.Where(q => q.UserName.Contains(query));
            }

            if (startDate.HasValue)
            {
                command = command.Where(q => q.LastLoginDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                command = command.Where(q => q.LastLoginDate <= endDate.Value);
            }

            if (!Enum.TryParse(sortingBy, out SortingOption sortingOption))
            {
                sortingOption = SortingOption.Latest;
            }

            command = sortingOption switch
            {
                SortingOption.Latest => command.OrderByDescending(r => r.LastLoginDate),
                SortingOption.Earliest => command.OrderBy(r => r.LastLoginDate),
                SortingOption.NameAz => command.OrderBy(r => r.UserName),
                SortingOption.NameZa => command.OrderByDescending(r => r.UserName),
                _ => command
            };

            var refTotalRecords = await command.CountAsync();

            if (pageIndex != -1 && pageSize != -1)
                command = command.Skip(pageIndex * pageSize).Take(pageSize);

            var aspNetUsers = await command.Select(p => new EFAspNetUsers
            {
                IsApproved = p.IsApproved,
                IsLockedOut = p.IsLockedOut,
                Comment = p.Comment,
                CreationDate = p.CreationDate,
                LastLoginDate = p.LastLoginDate,
                LastLockoutDate = p.LastLockoutDate,
                UserName = p.UserName,
                Email = p.Email
            }).ToListAsync();

            return (aspNetUsers, refTotalRecords);
        }

        #endregion
    }

    public enum SortingOption
    {
        [Display(Name = "Last logged-in latest")]
        Latest,

        [Display(Name = "Last logged-in earliest")]
        Earliest,

        [Display(Name = "Signum A-Z")]
        NameAz,

        [Display(Name = "Signum Z-A")]
        NameZa,
    }
}