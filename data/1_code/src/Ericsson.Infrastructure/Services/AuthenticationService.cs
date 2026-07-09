using EPiServer.Security;
using Ericsson.Configuration.SsoSettings;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.RedisCache;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.AvaamoBots;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Graph;
using Ericsson.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Polly;
using Polly.Timeout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using EPiServer.Cms.UI.AspNetIdentity;
using EPiServer.ServiceLocation;
using EPiServer.Shell.Security;
using Ericsson.Configuration;

namespace Ericsson.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IGlobalizationService _globalizationService;
        private readonly IRedisCacheHelpers _redisCacheHelpers;
        private readonly IWebsiteLogger _logger;
        private readonly IBusinessPortalFeedService _businessPortalFeedService;
        private readonly ISettingRepository _settingRepository;
        private readonly IAvaamoBotTokenService _avaamoBotTokenService;
        private readonly SsoSettingsSection _ssoSettings;
        private readonly MembershipContext _membershipContext;
        private readonly GeneralConfiguration _generalConfiguration;

        public AuthenticationService(IGlobalizationService globalizationService,
             ISynchronizingUserService synchronizingUserService,
             IRedisCacheHelpers redisCacheHelpers,
             IWebsiteLogger logger,
             IBusinessPortalFeedService businessPortalFeedService,
             ISettingRepository settingRepository,
             IAvaamoBotTokenService avaamoBotTokenService,
             SsoSettingsSection ssoSettings, 
             MembershipContext membershipContext, 
             GeneralConfiguration generalConfiguration)
        {
            _globalizationService = globalizationService;
            _logger = logger;
            _ssoSettings = ssoSettings;
            _redisCacheHelpers = redisCacheHelpers;
            _businessPortalFeedService = businessPortalFeedService;
            _settingRepository = settingRepository;
            _avaamoBotTokenService = avaamoBotTokenService;
            _membershipContext = membershipContext;
            _generalConfiguration = generalConfiguration;
        }

        public void CacheUserMarketWithAdClaim(AuthorizationCodeReceivedContext ctx)
        {
            var httpContext = ctx.HttpContext;
            var headerCountryCode = httpContext.Request.GetCountryFromHeader();
            var adCountryCode = ctx.Principal?.Identity.GetCountry();
            var globalMarketId = _globalizationService.GetGlobalMarketId();
            var marketId = _globalizationService.GetMarketIdByTwoCharactersMarketIdentifier(adCountryCode)
                ?? _globalizationService.GetMarketIdByTwoCharactersMarketIdentifier(headerCountryCode)
                ?? _globalizationService.GetMarketIdByMarketIdentifier(headerCountryCode)
                ?? globalMarketId;

            if (marketId.HasValue)
            {
                _globalizationService.CacheUserMarket(httpContext, ctx.Principal?.Identity, marketId.Value);
            }
            else
            {
                _logger.Error(
                    $"Could not get user market in these places: ad_claims='{adCountryCode}', request_header='{headerCountryCode}', global_market='{globalMarketId}'.");
            }
        }

        public async Task SyncMembershipsAsync(TokenValidatedContext ctx)
        {
            if (ctx.Principal?.Identity is ClaimsIdentity claimsIdentity)
            {
                await SyncUserAndRolesToDatabaseAsync(claimsIdentity);
                var isCmsUser = Global.CmsUsers.Any(t => claimsIdentity.HasClaim(ClaimTypes.Role, t));

                // Save data to custom table for Last Logged In Users report.
                if (isCmsUser)
                {
                    var application = _membershipContext.Applications.First();
                    var user = _membershipContext.Users.FirstOrDefault(t =>
                        t.UserName.ToLower() == claimsIdentity.Name.ToLower());
                    if (user == null)
                    {
                        user = new User
                        {
                            ApplicationId = application.ApplicationId,
                            UserName = claimsIdentity.Name,
                            IsAnonymous = false,
                            LastActivityDate = DateTime.Now
                        };
                        _membershipContext.Add(user);
                    }

                    // Update last login membership if no member found create one
                    var membership = _membershipContext.Memberships.FirstOrDefault(t => t.UserId == user.UserId);
                    if (membership != null)
                    {
                        membership.LastLoginDate = DateTime.Now;
                        _membershipContext.Update(membership);
                        await _membershipContext.SaveChangesAsync();
                    }
                    else
                    {
                        membership = new MembershipEntity()
                        {
                            ApplicationId = application.ApplicationId,
                            UserId = user.UserId,
                            CreateDate = DateTime.Now,
                            Email = claimsIdentity.GetEmail(),
                            LastLoginDate = DateTime.Now,
                            FailedPasswordAnswerAttemptCount = 0,
                            FailedPasswordAnswerAttemptWindowsStart = DateTime.Now,
                            FailedPasswordAttemptCount = 0,
                            FailedPasswordAttemptWindowStart = DateTime.Now,
                            IsApproved = true,
                            IsLockedOut = false,
                            LastLockoutDate = DateTime.Now,
                            LastPasswordChangedDate = DateTime.Now,
                            Password = string.Empty,
                            PasswordAnswer = string.Empty,
                            PasswordFormat = 1,
                            PasswordQuestion = string.Empty,
                            PasswordSalt = string.Empty

                        };
                        _membershipContext.Add(membership);
                    }

                    await _membershipContext.SaveChangesAsync();
                }
            }
        }

        public void UpdateCommonUserClaims(TokenValidatedContext ctx)
        {
            var identity = ctx.Principal?.Identity as ClaimsIdentity;
            var userSignum = identity.FindFirstOrDefaultClaim(ClaimConstants.Signum);
            var upnClaim = identity.FindFirstOrDefaultClaim(ClaimTypes.Upn);
            if (!string.IsNullOrEmpty(upnClaim))
            {
                identity.AddCustomClaim(ClaimTypes.Email, upnClaim);
            }
            else
            {
                _logger.Error(
                    $"UPN claim does not exist in authentication ticket for the user: {userSignum}. User may sign-in, features depend on UPN (ex: Communities block) may not work.");
            }

            var nameClaim = identity.FindFirstOrDefaultClaim(ClaimTypes.Name);
            identity.AddCustomClaim(ClaimConstants.OriginalUsername, nameClaim);
            identity.AddCustomClaim(ClaimConstants.CustomerEmail, nameClaim);
            // overwrite name claim with signum
            identity.AddCustomClaim(ClaimTypes.Name, userSignum);

            string userCountry = identity.GetCountry();
            if (!string.IsNullOrEmpty(userCountry))
            {
                identity.AddCustomClaim(ClaimTypes.Country, userCountry);
            }
            else
            {
                _logger.Error(
                    $"Country claim does not exist in authentication ticket for the user: {userSignum}. User may sign-in, but Market selection may not work.");
            }
        }

        public async Task AddDefaultPortalAccountNameToSession(ISession session, ClaimsIdentity identity,
            List<UserPortalProfile> accounts)
        {
            var signum = identity.GetSignum().ToLower();
            if (accounts == null || accounts.Count == 0)
            {
                return;
            }

            UserPortalProfile accountInfo = null;
            if (accounts?.Count == 1)
            {
                accountInfo = accounts[0];
            }
            else if (accounts?.Count > 1)
            {
                var cachedAccount = await _redisCacheHelpers.Get<Customer>(signum);
                if (cachedAccount != null)
                {
                    accountInfo = accounts
                        .FirstOrDefault(x => x.AccountId.ToString() == cachedAccount.CustomerProfile.AccountId);
                }
            }

            if (accountInfo != null)
            {
                session.SetCurrentPortalAccount(accountInfo.AccountId, accountInfo.Account, accountInfo.ProductManuals, accountInfo.IsSupplier, accountInfo.IsPartner);
            }
        }

        public async Task VerifyEBizAccessAsync(AuthorizationCodeReceivedContext ctx, string userSignum, bool isCmsUser)
        {
            try
            {
                await Policy.TimeoutAsync(_generalConfiguration.HttpClientTimeout > 0
                ? _generalConfiguration.HttpClientTimeout 
                : Global.Timeout.TwoMinutes, TimeoutStrategy.Pessimistic).ExecuteAsync(async () =>
                {
                    List<UserPortalProfile> accounts = new List<UserPortalProfile>();
                    try
                    {
                        accounts = await _businessPortalFeedService.GetUserPortalProfilesAsync(userSignum);
                    }
                    catch (ApiGatewayDownException e)
                    {
                        _logger.Error(
                            $"API Gateway is down, can not verify Ebiz account for user : {userSignum}. Message: {e.Message}");
                        if (!isCmsUser)
                        {
                            // revoke authentication & redirect user if user is not a CMS user.
                            // Attempt to redirect user if flag is set & throw exception to cancel sign in process.
                            var redirectUrl = _settingRepository.GetApiGatewayRedirectUrl();
                            redirectUrl = !string.IsNullOrWhiteSpace(redirectUrl) ? redirectUrl : "/";
                            ctx.Response.Redirect(redirectUrl);
                            throw;
                        }
                    }

                    var isEbizUser = accounts?.Count > 0;
                    var identity = ctx.Principal?.Identity as ClaimsIdentity;
                    if (isEbizUser)
                    {
                        await AddDefaultPortalAccountNameToSession(ctx.HttpContext.Session, identity, accounts);
                        identity.AddCustomClaim(ClaimConstants.HasEBizAccess, "true");
                        var ecdCustomerData = await _businessPortalFeedService.MapCustomerEcdCompanyAsync(userSignum);
                        if (ecdCustomerData != null && !string.IsNullOrWhiteSpace(ecdCustomerData.Company))
                        {
                            identity.AddCustomClaim(ClaimConstants.Company, ecdCustomerData.Company);
                        }

                        //if user already has account in cms and EBiz access right, then add External Reviews rights
                        if (isCmsUser)
                        {
                            AddExternalReviewsRole(identity);
                        }
                    }
                    else
                    {
                        // Remove External Reviews right if user does not have EBiz access right
                        RemoveExternalReviewsRole(identity);
                        if (!isCmsUser)
                        {
                            _logger.Error($"User : {userSignum} doesn't have access to EBiz");
                        }
                    }

                    // Write log if user doesn't have Company in the claims
                    var hasCompany = false;
                    if (identity != null && identity.HasClaim(t => string.Equals(t.Type, ClaimConstants.Company)))
                    {
                        var userCompany = identity.FindFirst(ClaimConstants.Company);
                        if (!string.IsNullOrWhiteSpace(userCompany?.Value))
                        {
                            hasCompany = true;
                        }
                    }

                    if (!hasCompany)
                    {
                        var message =
                            $"Customer signum: {userSignum} does not have Company information.";
                        _logger.Error(message);
                    }
                });
            }
            catch (Exception ex)
            {
                if (ex is TimeoutRejectedException)
                {
                    _logger.Error(ex, "VerifyEBizAccessAsync did not response in expected time.");
                }

                if (!isCmsUser) { throw; }
            }
        }

        public void AddExternalReviewsRole(ClaimsIdentity identity)
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, Global.ExternalReviewsRole));
        }

        public void RemoveExternalReviewsRole(ClaimsIdentity identity)
        {
            var externalReviewClaim = identity.Claims.FirstOrDefault(t =>
                t.Type == ClaimTypes.Role && string.Equals(t.Value, Global.ExternalReviewsRole));
            if (externalReviewClaim != null)
                identity.TryRemoveClaim(externalReviewClaim);
        }

        /// <summary>
        /// Sync all groups in azure ad of current user to database, add if not exist
        /// </summary>
        /// <param name="claimsIdentity"></param>
        private async Task SyncUserAndRolesToDatabaseAsync(ClaimsIdentity claimsIdentity)
        {
            try
            {
                // get all ad user group in claims
                var remoteUserRolesName = claimsIdentity.Claims.Where(claim => claim.Type == ClaimTypes.Role)
                    .Select(claim => claim.Value).ToList();
                if (!remoteUserRolesName.Any())
                {
                    return;
                }

                var uuiRole = ServiceLocator.Current.GetInstance<UIRoleProvider>();
                // get all existing groups in db
                var allRolesNameInDb =
                    (await uuiRole.GetAllRolesAsync().ToListAsync()).Select(role => role.Name).ToList();
                // only add Azure Ad roles that doesn't exist in database
                var newerRoles = remoteUserRolesName.Where(userRole =>
                    !allRolesNameInDb.Contains(userRole, StringComparer.InvariantCultureIgnoreCase)).ToList();

                foreach (var newerRole in newerRoles)
                {
                    try
                    {
                        await uuiRole.CreateRoleAsync(newerRole);
                    }
                    catch (Exception e)
                    {
                        _logger.Error(e, $"Sync user roles {newerRole} error");
                    }
                }

                var uuiUser = ServiceLocator.Current.GetInstance<UIUserProvider>();

                var defaultPassword = "W$7f0AxQ@L3pR!1f";
                var userName = claimsIdentity.GetSignum();
                var existingUser = await uuiUser.GetUserAsync(claimsIdentity.Name);
                var userRoles = new List<string>();
                if (existingUser == null)
                {
                    var newUserResult = await uuiUser.CreateUserAsync(userName, defaultPassword, null, null, null, true);
                    if (newUserResult.Status != UIUserCreateStatus.Success)
                    {
                        throw new Exception($"Create user {userName} error: {string.Join(", ", newUserResult.Errors)}");
                    }

                    // when create new user, all roles from remote should be added to user
                    userRoles.AddRange(remoteUserRolesName);
                    existingUser = newUserResult.User;
                }
                else
                {
                    var dbUserRoles = await uuiRole.GetRolesForUserAsync(userName).ToListAsync();
                    // add newer roles that have been assigned from remote to user
                    var newerRolesFromRemote = remoteUserRolesName.Except(dbUserRoles);
                    userRoles.AddRange(newerRolesFromRemote);
                    
                    // remove all user roles that doesn't exist in remote user
                    var userRemoveRoles = dbUserRoles.Except(remoteUserRolesName).ToList();
                    if (userRemoveRoles.Any())
                    {
                        var removeUserRolesResult = await uuiRole.RemoveUserFromRolesAsync(userName, userRemoveRoles);
                        if (!removeUserRolesResult.Succeeded)
                        {
                            _logger.Error(
                                $"Remove roles {string.Join(",", userRemoveRoles)} from user {userName} has error: {string.Join(", ", removeUserRolesResult.Errors)}");
                        }
                    }
                }

                if (existingUser is ApplicationUser appUser && string.IsNullOrWhiteSpace(appUser.SecurityStamp))
                {
                    var userManager= ServiceLocator.Current.GetInstance<ServiceAccessor<ApplicationUserManager<ApplicationUser>>>();
                    var createSecurityTimestampResult = await userManager().UpdateSecurityStampAsync(appUser);
                    if (!createSecurityTimestampResult.Succeeded)
                    {
                        _logger.Error(
                            $"Create security timestamp for user {existingUser.Username} errors: {string.Join(", ", createSecurityTimestampResult.Errors)}");
                        return;
                    }
                }

                // update last login time of user
                existingUser.LastLoginDate = DateTime.UtcNow;
                await uuiUser.UpdateUserAsync(existingUser);

                // add newer remote roles to users
                if (userRoles.Any())
                {
                    var addUserToRolesResult =
                        await uuiRole.AddUserToRolesAsync(existingUser.Username, userRoles);
                    if (!addUserToRolesResult.Succeeded)
                    {
                        _logger.Error(
                            $"Add roles {string.Join(",", userRoles)} to user {userName}  has error: {string.Join(", ", addUserToRolesResult.Errors)}");
                    }

                }
            }
            catch (Exception e)
            {
                _logger.Error(e, "Sync user error");
            }
        }
    }
}
