using EPiServer.Personalization.VisitorGroups;
using EPiServer.Personalization.VisitorGroups.Criteria;
using Ericsson.Core.Services.Interfaces.Caching;
using Microsoft.AspNetCore.Http;
using System;

namespace Ericsson.Core.Business.VisitorGroups
{
    /// <summary>
    /// Creates a criterion base on referrer
    /// </summary>
    [VisitorGroupCriterion(Category = "URL Criteria", DisplayName = "Custom referrer", Description = "Creates a criterion base on referrer")]
    public class CustomReferrerVisitorGroupCriterion : CriterionBase<StartUrlModel>, ICdnCacheable
    {
        public override bool IsMatch(System.Security.Principal.IPrincipal principal, HttpContext httpContext)
        {
            return CompareWithCondition(Model.MatchType, httpContext.Request.Headers["Referer"].ToString(), Model.Url);
        }

        private bool CompareWithCondition(MatchStringType matchType, string url, string value)
        {
            bool isMatch;
            switch (matchType)
            {
                case MatchStringType.Equals:
                    isMatch = string.Equals(value, url, StringComparison.InvariantCultureIgnoreCase);
                    break;
                case MatchStringType.StartsWith:
                    isMatch = url.StartsWith(value, StringComparison.InvariantCultureIgnoreCase);
                    break;
                case MatchStringType.EndsWith:
                    isMatch = url.EndsWith(value, StringComparison.InvariantCultureIgnoreCase);
                    break;
                case MatchStringType.Contains:
                    isMatch = url.ToLower().Contains(value.ToLower());
                    break;
                default:
                    isMatch = false;
                    break;
            }

            return isMatch;
        }
    }
}
