using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Models.Dds.Cision
{
    /// <inheritdoc />
    /// <summary>
    /// Cision config model to store cision feed url, language & container Id
    /// </summary>
    /// <seealso cref="T:Ericsson.Core.Models.Dds.BaseDynamicDataModel" />
    [EPiServerDataStore(AutomaticallyRemapStore = true)]
    public class CisionFeedConfig: BaseDynamicDataModel
    {
        public string Language { get; set; }

        public string FeedUrl { get; set; }

        public int SiteSettingPageId { get; set; }
    }
}
