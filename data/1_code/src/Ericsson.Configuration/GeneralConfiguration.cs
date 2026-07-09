#nullable enable
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;

namespace Ericsson.Configuration
{
    public class GeneralConfiguration
    {
        private const string _sectionName = "General";
        private readonly IConfiguration _configuration;

        public GeneralConfiguration(IConfiguration configuration)
        {
            _configuration = configuration;
            configuration.GetSection(_sectionName).Bind(this);
        }

        public string? Environment => System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        public bool ApplicationInsightsJavascriptEnabled =>
            Convert.ToBoolean(_configuration["APPINSIGHTS_JAVASCRIPT_ENABLED"]);

        public string ApplicationInsightsInstrumentationKey => _configuration["APPINSIGHTS_INSTRUMENTATIONKEY"];

        public bool SchedulerUseFindSearch { get; set; }

        public string ServicesRequiringAuthorizationCall { get; set; } = string.Empty;

        public string[] ServicesNeedAuthorization
        {
            get
            {
                if (_servicesNeedAuthorization == null)
                {
                    _servicesNeedAuthorization = ServicesRequiringAuthorizationCall?.ToLower().Split(',') ?? [];
                }

                return _servicesNeedAuthorization;
            }
        }

        private string[]? _servicesNeedAuthorization;

        public int WordPerMinuteEstimateNumber { get; set; }

        public string VisibleHostnamePart { get; set; } = string.Empty;

        public int KoreaSiteId { get; set; }
        
        //Remove all unreferenced blocks which has not been modified for last NumberOfMonths months
        public int NumberOfMonths { get; set; }

        // Bright Edge account id
        public string BrightEdgeAccountId { get; set; } = string.Empty;

        //Enable swagger
        public bool SwaggerEnabled { get; set; }

        public bool IsProductionEnvironment => !string.IsNullOrEmpty(Environment) && Environment.Equals("Production", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Consent Manager cookie info api url
        /// </summary>
        public string CookieListInfoApi { get; set; }

        public int HttpClientTimeout { get; set; }
    }
}
