using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using EPiServer.Personalization.VisitorGroups;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Business.VisitorGroups.ExtranetApplication;

[VisitorGroupCriterion(Category = "Custom Criteria", DisplayName = "Extranet Application",
    Description = "Specify the application from ebiz that the content should be available")]
public class ExtranetApplicationCriterion : CriterionBase<ExtranetApplicationCriterionModel>
{
    private readonly IBusinessPortalFeedService _businessPortalFeedService;
    private readonly IRedisCacheHelpers _redisCacheHelpers;

    public ExtranetApplicationCriterion(IBusinessPortalFeedService businessPortalFeedService,
        IRedisCacheHelpers redisCacheHelpers)
    {
        _businessPortalFeedService = businessPortalFeedService;
        _redisCacheHelpers = redisCacheHelpers;
    }

    public override bool IsMatch(IPrincipal principal, HttpContext httpContext)
    {
        var userName = httpContext.User?.Identity?.Name;
        if (string.IsNullOrEmpty(userName))
        {
            return false;
        }

        var cacheKey = $"{userName}_extranet_tool_list";
        List<MyToolReadModel> toolList;
        var cacheResult = _redisCacheHelpers.Get<List<MyToolReadModel>>(cacheKey).Result;
        if (cacheResult != null)
        {
            toolList = cacheResult;
        }
        else
        {
            toolList = _businessPortalFeedService.GetMyToolsAsync(userName).Result.ToolList;
            _redisCacheHelpers.Set(cacheKey, toolList, TimeSpan.FromDays(1));
        }

        return toolList.Any(x => string.Equals(x.SystemId.ToString(), Model.SystemId));
    }
}