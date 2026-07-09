using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    /// <summary>
    /// UTM parameters Settings
    /// </summary>
    public class UtmConfiguration
    {
        private const string _sectionName = "Utm";

        public UtmConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public string Twitter
        {
            get; set;
        }
        public string Facebook
        {
            get; set;
        }
        public string LinkedIn
        {
            get; set;
        }
        public string Mail
        {
            get; set;
        }
    }
}
