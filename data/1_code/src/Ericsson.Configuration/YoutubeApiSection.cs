using Microsoft.Extensions.Configuration;
namespace Ericsson.Configuration
{
    public class YoutubeApiSection
    {
        private const string SectionName = "YoutubeApi";
        public YoutubeApiSection(IConfiguration configuration)
        {
            configuration.GetSection(SectionName).Bind(this);
        }
        
        public string ApiKey { get; set; }
        public string Endpoint { get; set; }
        public string Part { get; set; }
    }
}