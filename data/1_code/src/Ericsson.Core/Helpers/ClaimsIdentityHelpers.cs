using EPiServer.ServiceLocation;
using Ericsson.Core.Exceptions;
using Ericsson.Core.WebApi.Graph;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;

namespace Ericsson.Core.Helpers
{
    public static class ClaimsIdentityHelpers
    {
        public static string FindFirstValue(this ClaimsPrincipal identity, string type)
        {
            return identity.Claims.FirstOrDefault(c => c.Type.Equals(type))?.Value;
        }

        public static string GetUpnFromClaims(this ClaimsIdentity identity)
        {
            return identity.Claims.FirstOrDefault(c => c.Type.Equals(ClaimTypes.NameIdentifier))?.Value;
        }

        public static string GetNameFromClaims(this ClaimsIdentity identity)
        {
            return identity.FindFirstOrDefaultClaim(ClaimTypes.Name);
        }

        /// <summary>
        /// Gets the internal email ({signum}@xead.ericsson.com)} from claims.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        public static string GetInternalEmailFromClaims(this IIdentity identity)
        {
            if (identity != null && identity.IsAuthenticated)
            {
                if (identity is ClaimsIdentity claimsIdentity)
                    return claimsIdentity.Claims.FirstOrDefault(c => c.Type.Equals(ClaimTypes.Email))?.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the customer email (external - non ericsson email) from identity.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        public static string GetCustomerEmailFromIdentity(this IIdentity identity)
        {
            if (identity != null && identity.IsAuthenticated)
            {
                if (identity is ClaimsIdentity claimsIdentity)
                    return claimsIdentity.Claims.FirstOrDefault(c => c.Type.Equals(ClaimConstants.CustomerEmail))?.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// Adds the custom claim to the existing claim identity. Do NOTHING if the claimValue is null.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <param name="claimType">Type of the claim.</param>
        /// <param name="claimValue">The claim value.</param>
        public static void AddCustomClaim(this ClaimsIdentity identity, string claimType, string claimValue)
        {
            if (claimValue == null)
            {
                return; // bypass null exception because Claim value can not be null.
            }

            if (identity.HasClaim(t => t.Type.Equals(claimType)))
            {
                var oldClaim = identity.FindFirst(t => t.Type.Equals(claimType));
                identity.RemoveClaim(oldClaim);
            }

            var newClaim = new Claim(claimType, claimValue, ClaimValueTypes.String);
            identity.AddClaim(newClaim);
        }

        /// <summary>
        /// Gets the Account identifier for an MSAL.NET account from a <see cref="ClaimsPrincipal"/>
        /// </summary>
        /// <param name="claimsPrincipal">Claims principal</param>
        /// <returns>A string corresponding to an account identifier as defined in <see cref="Microsoft.Identity.Client.AccountId.Identifier"/></returns>
        public static string GetMsalAccountId(this ClaimsPrincipal claimsPrincipal)
        {
            string userObjectId = claimsPrincipal.GetObjectId();
            string tenantId = claimsPrincipal.GetTenantId();

            if (!string.IsNullOrWhiteSpace(userObjectId) && !string.IsNullOrWhiteSpace(tenantId))
            {
                return $"{userObjectId}.{tenantId}";
            }

            return null;
        }

        /// <summary>
        /// Gets the unique object ID associated with the <see cref="ClaimsPrincipal"/>
        /// </summary>
        /// <param name="claimsPrincipal">the <see cref="ClaimsPrincipal"/> from which to retrieve the unique object id</param>
        /// <remarks>This method returns the object ID both in case the developer has enabled or not claims mapping</remarks>
        /// <returns>Unique object ID of the identity, or <c>null</c> if it cannot be found</returns>
        public static string GetObjectId(this ClaimsPrincipal claimsPrincipal)
        {
            string userObjectId = claimsPrincipal.FindFirstValue(ClaimConstants.Oid);
            if (string.IsNullOrEmpty(userObjectId))
            {
                userObjectId = claimsPrincipal.FindFirstValue(ClaimConstants.ObjectId);
            }
            return userObjectId;
        }

        /// <summary>
        /// Gets the Tenant ID associated with the <see cref="ClaimsPrincipal"/>
        /// </summary>
        /// <param name="claimsPrincipal">the <see cref="ClaimsPrincipal"/> from which to retrieve the tenant id</param>
        /// <returns>Tenant ID of the identity, or <c>null</c> if it cannot be found</returns>
        /// <remarks>This method returns the object ID both in case the developer has enabled or not claims mapping</remarks>
        public static string GetTenantId(this ClaimsPrincipal claimsPrincipal)
        {
            string tenantId = claimsPrincipal.FindFirstValue(ClaimConstants.Tid);
            if (string.IsNullOrEmpty(tenantId))
            {
                tenantId = claimsPrincipal.FindFirstValue(ClaimConstants.TenantId);
            }
            return tenantId;
        }

        /// <summary>
        /// Gets the login-hint associated with a <see cref="ClaimsPrincipal"/>
        /// </summary>
        /// <param name="claimsPrincipal">Identity for which to complete the login-hint</param>
        /// <returns>login-hint for the identity, or <c>null</c> if it cannot be found</returns>
        public static string GetLoginHint(this ClaimsPrincipal claimsPrincipal)
        {
            return GetDisplayName(claimsPrincipal);
        }

        /// <summary>
        /// Gets the domain-hint associated with an identity
        /// </summary>
        /// <param name="claimsPrincipal">Identity for which to compute the domain-hint</param>
        /// <returns>domain-hint for the identity, or <c>null</c> if it cannot be found</returns>
        public static string GetDomainHint(this ClaimsPrincipal claimsPrincipal)
        {
            // Tenant for MSA accounts
            const string msaTenantId = "9188040d-6c67-4c5b-b112-36a304b66dad";

            var tenantId = GetTenantId(claimsPrincipal);
            string domainHint = string.IsNullOrWhiteSpace(tenantId)
                ? null
                : tenantId.Equals(msaTenantId, StringComparison.OrdinalIgnoreCase) ? "consumers" : "organizations";

            return domainHint;
        }

        /// <summary>
        /// Get the display name for the signed-in user, from the <see cref="ClaimsPrincipal"/>
        /// </summary>
        /// <param name="claimsPrincipal">Claims about the user/account</param>
        /// <returns>A string containing the display name for the user, as brought by Azure AD (v1.0) and Microsoft identity platform (v2.0) tokens,
        /// or <c>null</c> if the claims cannot be found</returns>
        /// <remarks>See https://docs.microsoft.com/azure/active-directory/develop/id-tokens#payload-claims </remarks>
        public static string GetDisplayName(this ClaimsPrincipal claimsPrincipal)
        {
            ClaimsIdentity identity = claimsPrincipal.Identity as ClaimsIdentity;
            return identity.GetDisplayName();
        }

        public static string GetDisplayName(this ClaimsIdentity identity)
        {
            // Use the claims in an Microsoft identity platform token first
            string displayName = identity.FindFirstOrDefaultClaim(ClaimConstants.PreferredUserName);

            // Otherwise fall back to the claims in an Azure AD v1.0 token
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = identity.FindFirstOrDefaultClaim(ClaimsIdentity.DefaultNameClaimType);
            }

            // Finally falling back to name
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = identity.FindFirstOrDefaultClaim(ClaimConstants.Name);
            }

            return displayName;
        }

        /// <summary>
        /// Determines whether the user identity has access to EBiz.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns>
        ///   <c>true</c> if the user identity has access to EBiz; otherwise, <c>false</c>.
        /// </returns>
        public static bool HasEBizAccess(this IIdentity identity)
        {
            return identity is ClaimsIdentity claimsIdentity && claimsIdentity.HasClaim(t => t.Type.Equals(ClaimConstants.HasEBizAccess));
        }

        /// <summary>
        /// Gets country of logged in customer
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetCountry(this IIdentity identity)
        {
            return identity.ToClaimsIdentity()?.FindFirstOrDefaultClaim(ClaimConstants.Country, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets country of logged in customer
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetCompanyFromIdentity(this IIdentity identity)
        {
            if (identity != null && identity.IsAuthenticated)
            {
                if (identity is ClaimsIdentity claimsIdentity)
                    return claimsIdentity.Claims.FirstOrDefault(c => c.Type.Equals(ClaimConstants.Company))?.Value;
            }
            return string.Empty;
        }

        public static string FindFirstOrDefaultClaim(
            this ClaimsIdentity claimsIdentity,
            string claimType,
            StringComparison compareType = StringComparison.Ordinal)
        {
            if (claimsIdentity != null && claimsIdentity.IsAuthenticated)
            {
                return claimsIdentity.Claims.FirstOrDefault(c => c.Type.Equals(claimType, compareType))?.Value;
            }

            return null;
        }

        public static bool IsLocalCmsUser(this IIdentity identity)
        {
            return identity is ClaimsIdentity claimsIdentity &&
                   claimsIdentity.HasClaim(t => t.Type.Equals(ClaimConstants.LocalCmsUser));
        }

        public static ClaimsIdentity SetCurrentPortalAccountId(this ClaimsIdentity identity, string accountId)
        {
            AddCustomClaim(identity, ClaimConstants.PortalAccountId, accountId);
            return identity;
        }

        /// <summary>
        /// Save new claims into cookies.
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static async Task SaveChangesAsync(this ClaimsIdentity identity)
        {
            var httpContextAccessor = ServiceLocator.Current.GetService<IHttpContextAccessor>();
            if (httpContextAccessor?.HttpContext != null)
            {
                // Sign user in again to persist change to claims.
                await httpContextAccessor.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            }
        }

        public static ClaimsIdentity ToClaimsIdentity(this IIdentity identity)
        {
            return (identity as ClaimsIdentity);
        }

        public static string GetSignum(this ClaimsIdentity identity)
        {
            return identity.FindFirstOrDefaultClaim(ClaimConstants.Signum) ?? throw new NotFoundException("Could not find signum in user claims.");
        }

        public static string GetFullName(this ClaimsIdentity identity)
        {
            return identity.FindFirstOrDefaultClaim(ClaimConstants.Name);
        }

        public static string GetFirstName(this ClaimsIdentity identity)
        {
            return identity.FindFirstOrDefaultClaim(ClaimTypes.GivenName);
        }

        public static string GetLastName(this ClaimsIdentity identity)
        {
            return identity.FindFirstOrDefaultClaim(ClaimTypes.Surname);
        }

        public static string GetEmail(this ClaimsIdentity identity)
        {
            return identity.FindFirstOrDefaultClaim(ClaimTypes.Email);
        }

        public static bool IsEgadUser(this ClaimsIdentity identity)
        {
            var signum = identity.GetSignum();
            return signum != null && signum.ToLowerInvariant().StartsWith("e");
        }

        public static bool IsInAnyRoles(this IPrincipal principal, params string[] roles)
        {
            return roles.Any(r => principal.IsInRole(r));
        }

        public static bool IsCmsAdmin(this IPrincipal principal)
        {
            return principal.IsInAnyRoles(Global.CmsAdmins);
        }

        public static bool IsCmsUser(this IPrincipal principal)
        {
            return principal.IsInAnyRoles(Global.CmsUsers);
        }

        public static bool IsCmsHubWeb(this IPrincipal principal)
        {
            return principal.IsInAnyRoles(Global.CmsHubWeb);
        }
    }
}