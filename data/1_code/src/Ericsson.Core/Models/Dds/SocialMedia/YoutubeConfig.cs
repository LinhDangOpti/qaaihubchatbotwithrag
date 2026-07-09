using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Models.Dds.SocialMedia
{
    [EPiServerDataStore(AutomaticallyRemapStore = true)]
    public class YoutubeConfig : BaseSocialMediaConfig
    {
        public string Handle { get; set; }

        public string DisplayName { get; set; }

    }
}
