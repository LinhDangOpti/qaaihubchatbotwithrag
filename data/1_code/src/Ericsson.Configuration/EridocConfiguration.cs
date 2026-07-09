using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    public class EridocConfiguration
    {
        private const string _sectionName = "EriDoc";

        public EridocConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public  string DocumentDetails { get; set; }
        public  string DownloadDocument { get; set; }
        public  string DocumentDetailsByDocumentNo { get; set; }
        public  string DownloadDocumentByDocumentNo { get; set; }
        public  string Username { get; set; }
        public  string Password { get; set; }
        public  string CfAccessClientId { get; set; }
        public  string CfAccessClientSecret { get; set; }
    }
}
