using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    public class QbankApiServiceConfiguration
    {
        private const string _sectionName = "QbankService";

        public QbankApiServiceConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public string GeometriesEndpoint { get; set; }
    }
}
