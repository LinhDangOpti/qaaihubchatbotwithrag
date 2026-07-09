using EPiServer.Cms.UI.AspNetIdentity;
using Ericsson.Core.Helpers;
using Ericsson.Core.WebApi.Graph;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ericsson.Website.Extensions.Initializations
{
    /// <summary>
    /// custom application sign in service of ms identity to add custom claims for user
    /// </summary>
    public class CustomApplicationSignInManager : ApplicationSignInManager<ApplicationUser>
    {
        public CustomApplicationSignInManager(UserManager<ApplicationUser> userManager,
            IHttpContextAccessor contextAccessor, IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
            IOptions<IdentityOptions> optionsAccessor, ILogger<SignInManager<ApplicationUser>> logger,
            IAuthenticationSchemeProvider schemes, IUserConfirmation<ApplicationUser> confirmation) : base(
            userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes, confirmation)
        {
        }

        public override async Task<ClaimsIdentity> GenerateUserIdentityAsync(ApplicationUser user,
            string authenticationTypes = null)
        {
            var claimsIdentity = await base.GenerateUserIdentityAsync(user, authenticationTypes);
            // due to our application need a signum for each user, by default cms doesn't have it
            // need to add email as signum
            claimsIdentity.AddCustomClaim(ClaimConstants.Signum, user.UserName ?? user.Email ?? "no-signum");
            claimsIdentity.AddCustomClaim(ClaimConstants.LocalCmsUser, true.ToString());
            return claimsIdentity;
        }
    }
}