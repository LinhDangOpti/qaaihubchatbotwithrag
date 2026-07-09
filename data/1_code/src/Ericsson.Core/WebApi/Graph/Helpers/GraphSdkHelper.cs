using Azure.Identity;
using Ericsson.Configuration;
using Microsoft.Graph;
using System.Net.Http.Headers;
using System.Security.Claims;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.WebApi.Graph.Helpers
{
    public class GraphSdkHelper : IGraphSdkHelper
    {
        private readonly IGraphAuthProvider _authProvider;
        private GraphServiceClient _graphClient;
        private readonly GraphConfiguration _graphConfiguration;
        private readonly IWebsiteLogger _logger;

        public GraphSdkHelper(IGraphAuthProvider authProvider, 
            GraphConfiguration graphConfiguration,
            IWebsiteLogger logger)
        {
            _authProvider = authProvider;
            _graphConfiguration = graphConfiguration;
            _logger = logger;
        }

        // Get an authenticated Microsoft Graph Service client.
        public GraphServiceClient GetAuthenticatedClient(ClaimsIdentity userIdentity,  string scope = null)
        {
            _graphClient = new GraphServiceClient(new DelegateAuthenticationProvider(
                async requestMessage =>
                {
                    // Get user's id for token cache.
                    var identifier = userIdentity.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value + "." + userIdentity.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value;

                    // Passing tenant ID to the sample auth provider to use as a cache key
                    var accessToken = await _authProvider.GetUserAccessTokenAsync(identifier, scope);

                    // Append the access token to the request
                    requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                }));

            return _graphClient;
        }

        public GraphServiceClient GetAuthenticatedClient()
        {
            GraphServiceClient graphClient = null;

            try
            {
                var scopes = new[] { _graphConfiguration.MicrosoftDefaultScope };

                // Multi-tenant apps can use "common",
                // single-tenant apps must use the tenant ID from the Azure portal
                var tenantId = _graphConfiguration.TenantId;

                // Values from app registration
                var clientId = _graphConfiguration.ClientId;
                var clientSecret = _graphConfiguration.ClientSecret;

                // using Azure.Identity;
                var options = new TokenCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud
                };

                var clientSecretCredential = new ClientSecretCredential(tenantId, clientId, clientSecret, options);

                graphClient = new GraphServiceClient(clientSecretCredential, scopes);
            }
            catch (ServiceException ex)
            {
               _logger.Error(ex,"Could not create a Graph Service Client");
            }

            return graphClient;
        }
    }
    public interface IGraphSdkHelper
    {
        GraphServiceClient GetAuthenticatedClient(ClaimsIdentity userIdentity,  string scope = null);

        // Get authenticated client for applications to run without user interaction 
        GraphServiceClient GetAuthenticatedClient();
    }
}
