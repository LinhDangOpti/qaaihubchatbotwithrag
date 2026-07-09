using Ericsson.Core.WebApi.Graph;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Helpers
{
    public static class SessionHelper
    {
        /// <summary>
        /// Get active portal name of user.
        /// </summary>
        /// <param name="session"></param>
        /// <returns></returns>
        public static string GetCurrentPortalAccountName(this ISession session)
        {
            return session.GetString(ClaimConstants.PortalAccountName);
        }

        public static string GetCurrentPortalAccountId(this ISession session)
        {
            return session.GetString(ClaimConstants.PortalAccountId);
        }

        public static string GetProductManuals(this ISession session)
        {
            return session.GetString(ClaimConstants.PortalProductManuals);
        }

        public static void SetCurrentPortalAccount(this ISession session, int accountId, string accountName, string productManuals, bool isSupplier, bool isPartner)
        {
            session.SetString(ClaimConstants.PortalAccountId, accountId.ToString());
            session.SetString(ClaimConstants.PortalAccountName, accountName);
            session.SetString(ClaimConstants.PortalProductManuals, productManuals ?? string.Empty);
            session.SetString(ClaimConstants.PortalAccountIsPartner, isPartner.ToString().ToLowerInvariant());
            session.SetString(ClaimConstants.PortalAccountIsSupplier, isSupplier.ToString().ToLowerInvariant());
        }

        public static void SetHasSubmittedHiddenEmailForm(this ISession session, bool value)
        {
            session.SetString(ClaimConstants.HasSubmittedHiddenEmailForm, value.ToString());
        }

        public static bool GetHasSubmittedHiddenEmailForm(this ISession session)
        {
            var value = session.GetString(ClaimConstants.HasSubmittedHiddenEmailForm);
            return !string.IsNullOrEmpty(value) && bool.Parse(value);
        }

        public static bool GetCurrentPortalAccountIsPartner(this ISession session)
        {
            return session.GetString(ClaimConstants.PortalAccountIsPartner) == "true";
        }

        public static bool GetCurrentPortalAccountIsSupplier(this ISession session)
        {
            return session.GetString(ClaimConstants.PortalAccountIsSupplier) == "true";
        }
    }
}
