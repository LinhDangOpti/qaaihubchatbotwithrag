using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    public class CisionConfiguration
    {
        private const string _sectionName = "Cision";

        public CisionConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        /// <summary>
        /// Cision subscription form - Enpoint
        /// </summary>
        public string Endpoint { get; set; }

        /// <summary>
        /// Cision subscription form - All identifier
        /// </summary>
        public string AllIdentifier { get; set; }

        /// <summary>
        /// Cision subscription form - Regulator identifier
        /// </summary>
        public string RegulatoryIdentifier { get; set; }

        /// <summary>
        /// Cision subscription form - Subscribe language
        /// </summary>
        public string SubscribeForLanguage { get; set; }

        /// <summary>
        /// Cision subscription form - Confirmation email language
        /// </summary>
        public string ReplyLanguage { get; set; }
    }
}
