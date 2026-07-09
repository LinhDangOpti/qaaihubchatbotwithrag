using System.Linq;
using System.ServiceModel.Syndication;
using System.Xml;
namespace Ericsson.Core.Models.PodcastRss
{
    //Override WriteTo method
    public class Rss20FeedFormatterExtend : Rss20FeedFormatter
    {
        public ItunesSyndicationFeed FeedToWrite { get; set; }

        public Rss20FeedFormatterExtend(ItunesSyndicationFeed feed) : base(feed)
        {
            FeedToWrite = new ItunesSyndicationFeed
            {
                CopyrightFeed = feed.CopyrightFeed,
                LanguageFeed = feed.LanguageFeed,
                TitleFeed = feed.TitleFeed,
                DescriptionFeed = feed.DescriptionFeed,
                LinkFeed = feed.LinkFeed,
                PubDateFeed = feed.PubDateFeed,
                ImageUrlFeed = feed.ImageUrlFeed,
                KeywordFeed = feed.KeywordFeed,
                CategoryFeed = feed.CategoryFeed,
                ExplicitFeed = feed.ExplicitFeed,
                OwnerEmailFeed = feed.OwnerEmailFeed,
                Author = feed.Author,

                ItunesItems = feed.ItunesItems.Select(iturnsItem => new ItunesItem
                {
                    TitleItem = iturnsItem.TitleItem,
                    DescriptionItem = iturnsItem.DescriptionItem,
                    LinkItem = iturnsItem.LinkItem,
                    PubDateItem = iturnsItem.PubDateItem,
                    GuidItem = iturnsItem.GuidItem,
                    ImageUrlItem = iturnsItem.ImageUrlItem,
                    ExplicitItem = iturnsItem.ExplicitItem,
                    UrlFileItem = iturnsItem.UrlFileItem,
                    LengthFileItem = iturnsItem.LengthFileItem,
                    TypeFileItem = iturnsItem.TypeFileItem,
                    DurationItem = iturnsItem.DurationItem
                }).ToList()
            };
        }

        public override void WriteTo(XmlWriter writer)
        {
            //feed for rss element
            writer.WriteStartElement("rss");
            writer.WriteAttributeString("version", "2.0");
            writer.WriteAttributeString("xmlns", "itunes", null, "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteAttributeString("xmlns", "content", null, "http://purl.org/rss/1.0/modules/content/");
            writer.WriteAttributeString("xmlns", "googleplay", null, "http://www.google.com/schemas/play-podcasts/1.0");

            //feed for channel element
            writer.WriteStartElement("channel");

            writer.WriteStartElement("copyright");
            writer.WriteValue(FeedToWrite.CopyrightFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("language");
            writer.WriteValue(FeedToWrite.LanguageFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("itunes", "author", "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteValue(FeedToWrite.Author);
            writer.WriteEndElement();

            writer.WriteStartElement("title");
            writer.WriteValue(FeedToWrite.TitleFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("description");
            writer.WriteValue(FeedToWrite.DescriptionFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("link");
            writer.WriteValue(FeedToWrite.LinkFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("pubDate");
            writer.WriteValue(FeedToWrite.PubDateFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("itunes", "image", "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteAttributeString("href", FeedToWrite.ImageUrlFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("itunes", "keyword", "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteValue(FeedToWrite.KeywordFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("itunes", "category", "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteAttributeString("text", FeedToWrite.CategoryFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("itunes", "explicit", "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteValue(FeedToWrite.ExplicitFeed);
            writer.WriteEndElement();

            writer.WriteStartElement("itunes", "owner", "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteStartElement("itunes", "email", "http://www.itunes.com/dtds/podcast-1.0.dtd");
            writer.WriteValue(FeedToWrite.OwnerEmailFeed);
            writer.WriteEndElement();
            writer.WriteEndElement();

            //loop for items element
            foreach (var item in FeedToWrite.ItunesItems)
            {
                writer.WriteStartElement("item");

                writer.WriteStartElement("title");
                writer.WriteValue(item.TitleItem);
                writer.WriteEndElement();

                writer.WriteStartElement("description");
                writer.WriteValue(item.DescriptionItem);
                writer.WriteEndElement();

                writer.WriteStartElement("link");
                writer.WriteValue(item.LinkItem);
                writer.WriteEndElement();

                writer.WriteStartElement("pubDate");
                writer.WriteValue(item.PubDateItem);
                writer.WriteEndElement();

                writer.WriteStartElement("enclosure");
                writer.WriteAttributeString("url", item.UrlFileItem);
                writer.WriteAttributeString("length", item.LengthFileItem);
                writer.WriteAttributeString("type", item.TypeFileItem);
                writer.WriteEndElement();

                writer.WriteStartElement("guid");
                writer.WriteValue(item.GuidItem);
                writer.WriteEndElement();

                writer.WriteStartElement("itunes", "image", "http://www.itunes.com/dtds/podcast-1.0.dtd");
                writer.WriteAttributeString("href", item.ImageUrlItem);
                writer.WriteEndElement();

                writer.WriteStartElement("itunes", "explicit", "http://www.itunes.com/dtds/podcast-1.0.dtd");
                writer.WriteValue(item.ExplicitItem);
                writer.WriteEndElement();

                writer.WriteStartElement("itunes", "duration", "http://www.itunes.com/dtds/podcast-1.0.dtd");
                writer.WriteValue(item.DurationItem);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
        }
    }
}