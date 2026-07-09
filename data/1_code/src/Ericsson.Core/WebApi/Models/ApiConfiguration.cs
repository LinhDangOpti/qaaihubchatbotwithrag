using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Models
{
    public class ApiConfiguration
    {
        //OAuth2
        public string ApiService;
        public string BaseAddress;
        public string RequestUri;
        public string ApiKey;
        public string ClientId;
        public string ClientSecret;
        public string Scope;
        public string MediaType;

        //Basic authentication
        public string Username;
        public string Password;
        public string CloudFlareAccessClientId;
        public string CloudFlareAccessClientSecret;

        //Extra parameters
        public string TokenCacheKey { get; set; }
        public bool Allow404 { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public Dictionary<string, string> QueryParams { get; set; }
    }
}