using System;
using System.Linq;
using EPiServer.Core;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;

namespace Ericsson.Website.WebApi.Helpers
{
    /// <summary>
    /// This class contains model conversion methods to convert EPiServer model type to Web API model type for serialization
    /// </summary>
    public static class ModelConversionExtensions
    {
        /// <summary>
        /// Convert Paged result model of EPiServer content type to List with paging model of Web API model type. Conversion is done by the function passed as a parameter.
        /// </summary>
        /// <typeparam name="T1">The type of the EPiServer content.</typeparam>
        /// <typeparam name="T2">The type of the Web API model.</typeparam>
        /// <param name="pagedResultModel">The paged result model.</param>
        /// <param name="conversionFunction">The conversion function.</param>
        /// <returns></returns>
        public static ListWithPagingModel<T2> ToApiModel<T1, T2>(this PagedResultModel<T1> pagedResultModel, Func<T1, T2> conversionFunction) 
            where T1: PageData where T2: ApiContentModel
        {
            var result = new ListWithPagingModel<T2>
            {
                PageSize = pagedResultModel.PageSize,
                PageNum = pagedResultModel.PageNumber,
                Total = pagedResultModel.TotalMatching,
                Data = pagedResultModel.Items?.Select(conversionFunction).ToList()
            };

            return result;
        }
    }
}