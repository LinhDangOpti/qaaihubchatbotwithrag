using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Graph.TokenCache;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Graph;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace Ericsson.Core.WebApi.Graph.Helpers
{
    public class GraphAuthProvider : IGraphAuthProvider
    {
        private IConfidentialClientApplication _app;
        private readonly string[] _scopes;
        private readonly IWebsiteLogger _logger;

        public GraphAuthProvider(
            IMsalTokenCacheProvider tokenCacheProvider,
            IConfidentialClientApplication app,
            GraphConfiguration graphConfiguration,
            IWebsiteLogger logger)
        {
            _scopes = graphConfiguration.Scope.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            // app can be null if this service is requested in background thread
            if (app != null)
            {
                _app = app;
                // Initialize token cache providers
                tokenCacheProvider.InitializeAsync(_app.AppTokenCache);
                tokenCacheProvider.InitializeAsync(_app.UserTokenCache);
            }

            _logger = logger;
        }

        // Gets an access token. First tries to get the access token from the token cache.
        // Using password (secret) to authenticate. Production apps should use a certificate.
        public async Task<string> GetUserAccessTokenAsync(string msalAccountId, string scope = null)
        {
            if (string.IsNullOrEmpty(msalAccountId))
            {
                var user = ServiceLocator.Current.GetRequiredService<IHttpContextAccessor>().HttpContext.User;
                var error = new
                {
                    user.Identity.IsAuthenticated,
                    user.Identity.Name,
                };
                _logger.Error($"MsalAccountIdNotFound: {JsonConvert.SerializeObject(error)}.");
            }

            var account = await _app.GetAccountAsync(msalAccountId);
            if (account == null)
            {
                throw new ServiceException(new Error
                {
                    Code = "TokenNotFound",
                    Message = $"User '{msalAccountId}' was not found in token cache. Maybe the server was restarted."
                });
            }

            try
            {
                AuthenticationResult result;
                if (!string.IsNullOrEmpty(scope))
                {
                    var scopes = scope.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
                    result = await _app.AcquireTokenSilent(scopes, account).ExecuteAsync();
                }
                else
                {
                    result = await _app.AcquireTokenSilent(_scopes, account).ExecuteAsync();
                }
                return result.AccessToken;
            }

            // Unable to retrieve the access token silently.
            catch (Exception e)
            {
                _logger.Error(e);
                throw new ServiceException(new Error
                {
                    Code = GraphErrorCode.AuthenticationFailure.ToString(),
                    Message = "Caller needs to authenticate. Unable to retrieve the access token silently."
                });
            }
        }

        public async Task<AuthenticationResult> GetUserAccessTokenByAuthorizationCode(string authorizationCode)
        {
            var result = await _app.AcquireTokenByAuthorizationCode(_scopes, authorizationCode).ExecuteAsync().ConfigureAwait(false);
            return result;
        }
    }

    public interface IGraphAuthProvider
    {
        Task<string> GetUserAccessTokenAsync(string userId, string scope = null);

        Task<AuthenticationResult> GetUserAccessTokenByAuthorizationCode(string authorizationCode);
    }
}
