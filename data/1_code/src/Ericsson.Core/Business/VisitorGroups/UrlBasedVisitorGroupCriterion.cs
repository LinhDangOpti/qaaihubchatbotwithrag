using EPiServer.Personalization.VisitorGroups;
using EPiServer.Personalization.VisitorGroups.Criteria;
using Ericsson.Core.Services.Interfaces.Caching;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;

namespace Ericsson.Core.Business.VisitorGroups
{
    /// <summary>
    /// Creates a criterion base on request url
    /// </summary>
    [VisitorGroupCriterion(Category = "URL Criteria", DisplayName = "Request Url", Description = "Creates a criterion base on request url")]
    public class UrlBasedVisitorGroupCriterion : CriterionBase<StartUrlModel>, ICdnCacheable
    {
        public override bool IsMatch(System.Security.Principal.IPrincipal principal, HttpContext httpContext)
        {
            var url = httpContext.Request.GetEncodedUrl();
            return !(string.IsNullOrWhiteSpace(url)) && CompareWithCondition(Model.MatchType, url, Model.Url);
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
