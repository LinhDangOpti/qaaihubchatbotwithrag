using System.Collections.Generic;
using System.ServiceModel.Syndication;


namespace Ericsson.Core.Models.PodcastRss
{
    public class ItunesSyndicationFeed : SyndicationFeed
    {
        public string CopyrightFeed { get; set; }
        public string LanguageFeed { get; set; }
        public string TitleFeed { get; set; }
        public string DescriptionFeed { get; set; }
        public string LinkFeed { get; set; }
        public string PubDateFeed { get; set; }
        public string ImageUrlFeed { get; set; }
        public string KeywordFeed { get; set; }
        public string CategoryFeed { get; set; }
        public string ExplicitFeed { get; set; }
        public string OwnerEmailFeed { get; set; }
        public string Author { get; set; }
        public List<ItunesItem> ItunesItems { get; set; }
    }
}
