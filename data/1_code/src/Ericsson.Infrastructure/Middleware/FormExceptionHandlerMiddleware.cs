using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Forms.Core.Models;
using EPiServer.Forms.Helpers.Internal;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Primitives;

namespace Ericsson.Infrastructure.Middleware;

/// <summary>
/// Handle exception which thrown in data submission
/// </summary>
public class FormExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IEricssonLogRepository _ericssonLogRepository;

    public FormExceptionHandlerMiddleware(RequestDelegate next, 
        IEricssonLogRepository ericssonLogRepository)
    {
        _next = next;
        _ericssonLogRepository = ericssonLogRepository;
    }
    
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (!context.Request.GetDisplayUrl().Contains("EPiServer.Forms/DataSubmit/Submit")) throw;
            
            var submittedData = GetRawSubmittedData(context);
            
            var formGuide = submittedData["__FormGuid"];
            var formLanguage = submittedData["__FormLanguage"];
                
            if (!string.IsNullOrEmpty(formGuide))
            {
                var formIdentity = new FormIdentity()
                {
                    Guid = new Guid(formGuide),
                    Language = formLanguage
                };

                var formContainerBlock = formIdentity.GetFormBlock();
                    
                await _ericssonLogRepository.AddAsync(new EricssonLog
                {
                    ContentId = formContainerBlock.Content.ContentLink.ID,
                    Type = "EPiServer.Forms",
                    LogData = ToString(submittedData),
                    Message = ex.ToString(),
                });

                await _ericssonLogRepository.SaveChangesAsync();
                    
            }

            throw;
        }
    }
    
    internal NameValueCollection ToNameValueCollection(IDictionary<string, string> dict) => dict.Aggregate(new NameValueCollection(), (Func<NameValueCollection, KeyValuePair<string, string>, NameValueCollection>) ((seed, current) =>
    {
        seed.Add(current.Key, current.Value);
        return seed;
    }));

    internal NameValueCollection GetRawSubmittedData(HttpContext context)
    {
        var formData = ToNameValueCollection(context.Request.Form.ToDictionary((Func<KeyValuePair<string, StringValues>, string>) (x => x.Key), (Func<KeyValuePair<string, StringValues>, string>) (x => x.Value.ToString())));
        var queryData = ToNameValueCollection(context.Request.Query.ToDictionary((Func<KeyValuePair<string, StringValues>, string>) (x => x.Key), (Func<KeyValuePair<string, StringValues>, string>) (x => x.Value.ToString())));
        var rawSubmittedData = string.Equals(context.Request.Method, FormMethod.Post.ToString(), StringComparison.OrdinalIgnoreCase) ? formData : queryData;

        var filteredData = new NameValueCollection();
        
        //remove all user input data for information security
        foreach (var key in rawSubmittedData.AllKeys)
        {
            if (key != null && key.StartsWith("__Form"))
            {
                filteredData.Add(key, rawSubmittedData[key]);
            }
        }
        
        return filteredData;
    }

    internal string ToString(NameValueCollection collection)
    {
        var array = (from key in collection.AllKeys
            from value in collection.GetValues(key)
            select $"{key}={value}").ToArray();
        
        return string.Join("&", array);
    }
}