using System.Collections.Generic;

namespace Ericsson.Website.Reports.LastLoggedInUsers.ViewModels
{
    public class LastLoggedInUserViewModel
    {
        /// <summary>
        /// Total records
        /// </summary>
        public int TotalRecords { get; set; }

        /// <summary>
        /// Membership user collection
        /// </summary>
        public List<EFAspNetUsers> Users { get; set; }

        /// <summary>
        /// The query to search, can be username or email
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// Last logged-in start date
        /// </summary>
        public string StartDate { get; set; }

        /// <summary>
        /// Last logged-in end date
        /// </summary>
        public string EndDate { get; set; }

        /// <summary>
        /// Current page
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Page size
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// Sorting by latest, name, email
        /// </summary>
        public string SortingBy { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public LastLoggedInUserViewModel() { }
    }
}