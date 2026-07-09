using System;
using System.Buffers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Ericsson.Website.WebAPI.Attributes
{
    /// <summary>
    /// Custom attribute to add Pascal Camel json formatter to API controllers.
    /// </summary>
    /// <seealso cref="System.Attribute" />
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Filters.IResultFilter" />
    public class JsonCamelCaseAttribute : Attribute, IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is not JsonResult jsonResult)
            {
                return;
            }

            if (jsonResult.SerializerSettings is not JsonSerializerSettings serializerSettings)
            {
                serializerSettings = new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    Formatting = Formatting.None
                };
            }
            else
            {
                serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            }

        }
        public void OnResultExecuted(ResultExecutedContext context)
        {
        }
    }
}