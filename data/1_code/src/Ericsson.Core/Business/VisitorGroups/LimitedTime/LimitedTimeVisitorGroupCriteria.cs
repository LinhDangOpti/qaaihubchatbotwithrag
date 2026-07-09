using System;
using System.Security.Principal;
using EPiServer.Personalization.VisitorGroups;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Business.VisitorGroups.LimitedTime;

/// <summary>
/// Add a new visitor group to show content based on it limited time use
/// </summary>
[VisitorGroupCriterion(Category = "Custom Criteria", DisplayName = "Limited Time", Description = "Specify the days from this date that the content should be available")]
public class LimitedTimeVisitorGroupCriteria : CriterionBase<LimitedTimeVisitorGroupCriteriaModel>
{
    public override bool IsMatch(IPrincipal principal, HttpContext httpContext)
    {
        if (Model.NumberOfDays > 0 && !string.IsNullOrEmpty(Model.QueryParamName) && !string.IsNullOrEmpty(httpContext.Request.Query[Model.QueryParamName]))
        {
            string inputDate = httpContext.Request.Query[Model.QueryParamName];

            if (DateTime.TryParse(inputDate, out var validFromDate))
            {
                return DateTime.Compare(DateTime.Now, validFromDate.AddDays(Model.NumberOfDays)) < 0;
            }
        }

        return false;
    }
}