using System;
using System.Collections.Generic;
using Ericsson.Core.Models;
using Ericsson.Website.WebApi.Models.Entities;

namespace Ericsson.Website.WebApi.Models
{

    public class ListWithPagingModel : WebApiModel
    {
        public static ListWithPagingModel<T> MapFrom<T>(PagingModel<T> pagingResult)
        {
            return new ListWithPagingModel<T>
            {
                Data = pagingResult.Items,
                PageNum = pagingResult.PageNumber,
                PageSize = pagingResult.PageSize,
                Total = pagingResult.Total,
                Result = true,
                TotalMilliseconds = pagingResult.QueryTime,
                QuerySourceType = pagingResult.QuerySourceType,
            };
        }
    }
    /// <inheritdoc />
    /// <summary>
    /// The Web API model type to get list of contents with paging.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="T:Ericsson.Website.WebApi.Models.WebApiModel" />
    public class ListWithPagingModel<T> : ListWithPagingModel
    {
        public static ListWithPagingModel<T> ErrorResult(string error)
        {
            return new ListWithPagingModel<T>()
            {
                Data = new List<T>(),
                PageNum = 1,
                PageSize = 1,
                Total = 0,
                ErrorMessage = error,
                Result = false
            };
        }
        
       
        
        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int PageSize { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNum { get; set; }

        /// <summary>
        /// Gets or sets the total number of items.
        /// </summary>
        /// <value>
        /// The total number of items.
        /// </value>
        public int Total { get; set; }

        /// <summary>
        /// Gets or sets the item list.
        /// </summary>
        /// <value>
        /// The the item list.
        /// </value>
        public IEnumerable<T> Data { get; set; }
    }
}