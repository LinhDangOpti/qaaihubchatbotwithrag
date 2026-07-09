using System;
using System.Linq;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ericsson.Website.WebAPI.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ConvertApiModelAttribute : Attribute, IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not OkObjectResult okObjectResult)
        {
            return;
        }

        if (okObjectResult.Value is not ListWithPagingModel<PublicContentModel> listWithPagingModel)
        {
            return;
        }

        var settingsPage = SiteSettingHelpers.CurrentSiteSetting;
        if (settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer?.Any() != true)
        {
            return;
        }

        var contentTypeIdsUsePublishDate = settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer
            .Select(_=>_.ID).ToList();

        string GetDateFormat(DateTime? date)
        {
            return (date ?? DateTime.MinValue).ToString(Global.DateTimeFormats.DateOnlyFormat);
        }

        foreach (var item in listWithPagingModel.Data)
        {
            if (item.Content is not PublicContentPage publicContentPage || publicContentPage.ContentTypeTag == null)
            {
                continue;
            }

            var isUsePublishedDate = contentTypeIdsUsePublishDate.Contains(publicContentPage.ContentTypeTag.ID);
            item.PublishedDateString = GetDateFormat(isUsePublishedDate
                ? publicContentPage.StartPublish
                : publicContentPage.Changed);
        }
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
       
    }
}