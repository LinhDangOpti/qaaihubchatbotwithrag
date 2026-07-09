using Microsoft.Extensions.Configuration;
using System;

namespace Ericsson.Configuration.SsoSettings
{
    /// <summary>
    /// This class represent the ssoSettings section in web.config file. This section is used to configure ssoSettings across multiple hosts & environments.
    /// </summary>
    public class SsoSettingsSection
    {
        private const string _sectionName = "ssoSettings";

        public bool SsoEnabled { get; set; }

        /// <summary>
        /// Gets the open id connect cookie expiration time span defined in web.config file.
        /// </summary>
        /// <value>
        /// The open id connect cookie expiration time span.
        /// </value>
        public TimeSpan OpenIdConnectCookieExpiration { get; set; }

        /// <summary>
        /// Gets or sets the azure active directory instance.
        /// </summary>
        /// <value>
        /// The name of the azure active directory instance.
        /// </value>
        public string AADInstance { get; set; }

        /// <summary>
        /// Gets or sets the Client Id.
        /// </summary>
        /// <value>
        /// The Client Id.
        /// </value>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets the Client Secret.
        /// </summary>
        /// <value>
        /// The Client Id.
        /// </value>
        public string ClientSecret { get; set; }

        /// <summary>
        /// Gets or sets the application id (for multi-tenant application).
        /// </summary>
        /// <value>
        /// The application id.
        /// </value>
        public string Authority { get; set; }

        /// <summary>
        /// Gets or sets the OAuth callback path.
        /// </summary>
        /// <value>
        /// The OAuth callback path.
        /// </value>
        public string CallbackPath { get; set; }

        /// <summary>
        /// Gets or sets the OAuth scope.
        /// </summary>
        /// <value>
        /// The OAuth scope.
        /// </value>
        public string Scope { get; set; }

        public SsoSettingsSection(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }
    }
}
