using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Provider
{
    /// <summary>
    /// Update user claims from cookie information
    /// </summary>
    public class CookieTicketStore : ITicketStore
    {
        private readonly IWebsiteLogger _websiteLogger;
        private readonly ICookieInformationService _cookieInformationService;

        public CookieTicketStore(IWebsiteLogger websiteLogger, ICookieInformationService cookieInformationService)
        {
            _websiteLogger = websiteLogger;
            _cookieInformationService = cookieInformationService;
        }

        public async Task<string> StoreAsync(AuthenticationTicket ticket)
        {
            try
            {
                if (ticket?.Principal.Identity is not ClaimsIdentity claimsIdentity)
                {
                    return null;
                }

                var sessionId =
                     claimsIdentity.Claims.FirstOrDefault(m => CookieInformationService.ClaimCookieSessionId == m.Type)?.Value;
                if (string.IsNullOrWhiteSpace(sessionId))
                {
                    _websiteLogger.Error($"sessionId is expired or not existed");
                }
                return sessionId;

            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "store custom ticket fail");
                return null;
            }
        }

        public async Task RenewAsync(string key, AuthenticationTicket ticket)
        {
            await _cookieInformationService.RemoveCache(key);
            await _cookieInformationService.InsertCache(key, ticket);
        }

        public Task<AuthenticationTicket> RetrieveAsync(string key)
        {
            return _cookieInformationService.GetCache(key);
        }

        public Task RemoveAsync(string key)
        {
            return _cookieInformationService.RemoveCache(key);
        }
    }
}
