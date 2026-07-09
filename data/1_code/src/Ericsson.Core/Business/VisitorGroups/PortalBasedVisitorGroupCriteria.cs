#nullable enable
using System;
using System.Security.Claims;
using EPiServer.Personalization.VisitorGroups;
using Ericsson.Core.Factories;
using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Business.VisitorGroups
{
    /// <summary>
    /// Customer Portal based cirteria
    /// </summary>
    [VisitorGroupCriterion(Category = "Custom Criteria", DisplayName = "Account Details", Description = "Customer Portal based criteria")]
    public class PortalBasedVisitorGroupCriteria : CriterionBase<PortalBasedVisitorGroupCriteriaModel>
    {
        public override bool IsMatch(System.Security.Principal.IPrincipal principal, HttpContext httpContext)
        {
            if (httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated && !string.IsNullOrEmpty(Model.AccountValue))
            {
                return CheckSearchType(Model.UserSearchType, Model.Condition, Model.AccountValue, httpContext);
            }

            return false;
        }

        private bool CheckSearchType(string searchType, string condition, string accountValue, HttpContext httpContext)
        {
            try
            {
                switch (searchType)
                {
                    case UserSearchTypeSelectionFactory.UserSearchTypeValue.Company:
                        return CompareWithCondition(condition, accountValue, httpContext.User.Identity.GetCompanyFromIdentity().ToLower());

                    case UserSearchTypeSelectionFactory.UserSearchTypeValue.Email:
                        return CompareWithCondition(condition, accountValue, httpContext.User.Identity.GetCustomerEmailFromIdentity().Split('@')[1].ToLower());

                    case UserSearchTypeSelectionFactory.UserSearchTypeValue.Name:
                        if (httpContext.User.Identity?.Name != null)
                        {
                            return CompareWithCondition(condition, accountValue, httpContext.User.Identity.Name.ToLower());
                        }

                        return false;

                    case UserSearchTypeSelectionFactory.UserSearchTypeValue.PortalAccountName:
                        return CompareWithCondition(condition, accountValue, (httpContext.Session.GetCurrentPortalAccountName() ?? string.Empty).ToLower());

                    case UserSearchTypeSelectionFactory.UserSearchTypeValue.PortalAccountIsPartner:
                        return CompareWithCondition(condition, accountValue, httpContext.Session.GetCurrentPortalAccountIsPartner() ? "yes" : "no");

                    case UserSearchTypeSelectionFactory.UserSearchTypeValue.PortalAccountIsSupplier:
                        return CompareWithCondition(condition, accountValue, httpContext.Session.GetCurrentPortalAccountIsSupplier() ? "yes" : "no");

                    default:
                        return false;
                }
            }
            catch (Exception e)
            {
                if (!httpContext.User.Identity.IsLocalCmsUser())
                {
                    Console.WriteLine(e);
                }
                return false;
            }
        }

        private bool CompareWithCondition(string condition, string accountValue, string value)
        {
            bool isMatch;
            switch (condition)
            {
                case FilterConditionSelectionFactory.FilterConditionValue.Equal:
                    isMatch = value.Equals(accountValue, StringComparison.OrdinalIgnoreCase);
                    break;
                case FilterConditionSelectionFactory.FilterConditionValue.NotEqual:
                    isMatch = !value.Equals(accountValue, StringComparison.OrdinalIgnoreCase);
                    break;
                case FilterConditionSelectionFactory.FilterConditionValue.StartsWith:
                    isMatch = value.StartsWith(accountValue, StringComparison.OrdinalIgnoreCase);
                    break;
                case FilterConditionSelectionFactory.FilterConditionValue.EndsWith:
                    isMatch = value.EndsWith(accountValue, StringComparison.OrdinalIgnoreCase);
                    break;
                case FilterConditionSelectionFactory.FilterConditionValue.Include:
                    isMatch = value.Contains(accountValue, StringComparison.OrdinalIgnoreCase);
                    break;
                case FilterConditionSelectionFactory.FilterConditionValue.Exclude:
                    isMatch = !value.Contains(accountValue, StringComparison.OrdinalIgnoreCase);
                    break;
                default:
                    isMatch = false;
                    break;
            }

            return isMatch;
        }
    }
}