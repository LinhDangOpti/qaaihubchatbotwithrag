using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration.Kaltura
{
    public class KalturaSection
    {
        private const string _sectionName = "Kaltura";

        public KalturaSection(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public int PartnerId
        {
            get; set;
        }

        public string UserId
        {
            get; set;
        }

        public int HeroVideoUiConfId
        {
            get; set;
        }

        public string AdminSecret
        {
            get; set;
        }

        public string TokenId
        {
            get; set;
        }

        public string Token
        {
            get; set;
        }

        public string StartWidgetSessionUrl
        {
            get; set;
        }

        public string GetMediaUrl
        {
            get; set;
        }
    }
}