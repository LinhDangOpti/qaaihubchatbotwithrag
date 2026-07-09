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
    /// Custom attribute to add Pascal Case json formatter to API controllers.
    /// </summary>
    /// <seealso cref="System.Attribute" />
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Filters.IResultFilter" />
    public class JsonPascalCaseAttribute : Attribute, IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            var objectResult = context.Result as ObjectResult;
            if (objectResult != null)
            {
                var serializerSettings = new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver()
                };

                var jsonFormatter = new NewtonsoftJsonOutputFormatter(
                    serializerSettings,
                    ArrayPool<char>.Shared, new MvcOptions(), null);

                objectResult.Formatters.Add(jsonFormatter);
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {

        }
    }
}
