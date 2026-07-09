using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces
{
    public interface IAuthenticationService
    {
        void CacheUserMarketWithAdClaim(AuthorizationCodeReceivedContext ctx);

        Task SyncMembershipsAsync(TokenValidatedContext ctx);

        void UpdateCommonUserClaims(TokenValidatedContext ctx);

        Task AddDefaultPortalAccountNameToSession(ISession session, ClaimsIdentity identity, List<UserPortalProfile> accounts);

        Task VerifyEBizAccessAsync(AuthorizationCodeReceivedContext ctx, string userSignum, bool isCmsUser);

        void AddExternalReviewsRole(ClaimsIdentity identity);

        void RemoveExternalReviewsRole(ClaimsIdentity identity);
    }
}