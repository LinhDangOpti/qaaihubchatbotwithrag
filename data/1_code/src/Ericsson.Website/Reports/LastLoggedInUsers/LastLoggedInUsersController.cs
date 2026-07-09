using Ericsson.Website.Reports.LastLoggedInUsers.Helpers;
using Ericsson.Website.Reports.LastLoggedInUsers.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Ericsson.Website.Reports.LastLoggedInUsers
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
    [Route("last-login-user")]
    public class LastLoggedInUsersController(QueryHelper newQueryHelper) : Controller
    {

        [Route("index")]
        public async Task<ActionResult> Index(string query,string sortingBy, int? pageSize, int? page, DateTime? startDate, DateTime? endDate)
        {
            var currentPage = page ?? 1;
            var currentPageSize = pageSize ?? 20;

            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                startDate = null;
                endDate = null;

                ViewBag.DateCompareError = true;
            }

            startDate = startDate?.Date;
            endDate = endDate?.Date.Add(new TimeSpan(23, 59, 59));

            var membershipUsers = await newQueryHelper.FindUsersByQuery(query,sortingBy, startDate, endDate, currentPage - 1,
                currentPageSize);

            var model = new LastLoggedInUserViewModel
            {
                Query = query,
                StartDate = startDate?.ToString("yyyy-MM-dd") ?? "",
                EndDate = endDate?.ToString("yyyy-MM-dd") ?? "",

                Page = currentPage,
                PageSize = currentPageSize,
                Users = membershipUsers.aspNetUsers,
                TotalRecords = membershipUsers.totalRecords,
                SortingBy = sortingBy
            };

            return View("~/Reports/LastLoggedInUsers/Views/Index.cshtml", model);
        }
    }
}