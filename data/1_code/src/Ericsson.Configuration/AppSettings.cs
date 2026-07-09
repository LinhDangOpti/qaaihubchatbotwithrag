using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Configuration
{
    public class AppSettings
    {
        private readonly IConfiguration _configuration;

        public AppSettings(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        public bool SingleSignOnEnabled => _configuration.GetValue<bool>("ssoEnabled");

        /// <summary>
        /// LocalDevelopment | Integration | PreProduction | Production
        /// </summary>
        public static string EnvironmentName => ConfigurationManager.AppSettings["episerver:EnvironmentName"] ?? "Development";

        public static bool IsProductionEnvironment => !string.IsNullOrEmpty(EnvironmentName) && EnvironmentName.Equals("Production", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Gets a value indicating whether scheduled jobs (Cision import, PCAT import) will use Find search instead of database search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if scheduled jobs use Find search; otherwise, <c>false</c>.
        /// </value>
        public static bool SchedulerUseFindSearch =>
            Convert.ToBoolean(ConfigurationManager.AppSettings["scheduler:useFindSearch"]);

        /// <summary>
        /// Gets the custom log level in application configuration file. There is 6 levels: 0 => Off, 1 => Critical, 2 => Error, 3 => Warning, 4 => Debug, 5 => Info
        /// This property is used only for the custom log implementation in the site. Other EPiServer Logging functionalities will not be affected.
        /// </summary>
        /// <value>
        /// The custom log level.
        /// </value>
        public static int CustomLogLevel => Convert.ToInt32(ConfigurationManager.AppSettings["CustomLogLevel"]);


        public static string ServicesRequiringAuthorizationCall => ConfigurationManager.AppSettings["ServicesRequiringAuthorizationCall"];


        /// <summary>
        /// Gets the application insights instrumentation key. This key is used to inject a javascript tracking snippet to browser to collect performance data.
        /// </summary>
        /// <value>
        /// The application insights instrumentation key.
        /// </value>
        public static string ApplicationInsightsInstrumentationKey => ConfigurationManager.AppSettings["APPINSIGHTS_INSTRUMENTATIONKEY"];

        /// <summary>
        /// Gets a value indicating whether application insights browser tracking script is enabled (auto injected into all html contents).
        /// </summary>
        /// <value>
        ///   <c>true</c> if application insights browser tracking script is enabled; otherwise, <c>false</c>.
        /// </value>
        public static bool ApplicationInsightsJavascriptEnabled => Convert.ToBoolean(ConfigurationManager.AppSettings["APPINSIGHTS_JAVASCRIPT_ENABLED"]);

        /// <summary>
        /// Gets the visible hostname part (the host name to maximize Inded,Follow robot meta tag). Value should be in csv format.
        /// </summary>
        /// <value>
        /// The visible hostname part.
        /// </value>
        public static string VisibleHostnamePart => ConfigurationManager.AppSettings["VisibleHostnamePart"];

        /// <summary>
        /// Get public host that are allowed to be indexed. All items are in lowercase.
        /// </summary>
        public static IEnumerable<string> PublicHosts
        {
            get
            {
                if (string.IsNullOrEmpty(VisibleHostnamePart))
                {
                    return Enumerable.Empty<string>();
                }

                return VisibleHostnamePart.ToLowerInvariant().Split(',');
            }
        }

        public static string KoreaSiteId => ConfigurationManager.AppSettings["KoreaSiteId"];

        /// <summary>
        /// Gets the cookiebot ID
        /// </summary>
        /// <value>
        /// The cookiebot Id.
        /// </value>
        public static string CookieBotId => ConfigurationManager.AppSettings["cookiebotId"];

        /// <summary>
        /// Gets a value indicating whether gst search uses autocomplete feature.
        /// </summary>
        /// <value>
        ///   <c>true</c> if gst search uses autocomplete feature; otherwise, <c>false</c>.
        /// </value>
        public static bool GstUseAutocomplete => Convert.ToBoolean(ConfigurationManager.AppSettings["gst:useAutocomplete"]);

        public static bool SwaggerEnabled => Convert.ToBoolean(ConfigurationManager.AppSettings["swagger:enabled"]);

        // Remove all unreferenced blocks which has not been modified for last NumberOfMonths months 
        public static int NumberOfMonths => Convert.ToInt32(ConfigurationManager.AppSettings["NumberOfMonths"]);
    }
}