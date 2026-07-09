using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Image")]
    public class Image
    {
        [XmlElement(ElementName = "Title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "HighQualityUrl")]
        public string HighQualityUrl { get; set; }

        [XmlElement(ElementName = "LowQualityUrl")]
        public string LowQualityUrl { get; set; }

        [XmlElement(ElementName = "ThumbnailUrl")]
        public string ThumbnailUrl { get; set; }

        [XmlElement(ElementName = "DownloadUrl")]
        public string DownloadUrl { get; set; }

        [XmlElement(ElementName = "UrlTo100x100ArResized")]
        public string UrlTo100X100ArResized { get; set; }

        [XmlElement(ElementName = "UrlTo200x200ArResized")]
        public string UrlTo200X200ArResized { get; set; }

        [XmlElement(ElementName = "UrlTo400x400ArResized")]
        public string UrlTo400X400ArResized { get; set; }

        [XmlElement(ElementName = "UrlTo800x800ArResized")]
        public string UrlTo800X800ArResized { get; set; }

        [XmlElement(ElementName = "UrlTo100x100Thumbnail")]
        public string UrlTo100X100Thumbnail { get; set; }

        [XmlElement(ElementName = "UrlTo200x200Thumbnail")]
        public string UrlTo200X200Thumbnail { get; set; }

        [XmlElement(ElementName = "Keywords")]
        public Keywords Keywords { get; set; }

        [XmlAttribute(AttributeName = "CreateDateUtc")]
        public string CreateDateUtc { get; set; }

        [XmlAttribute(AttributeName = "FileName")]
        public string FileName { get; set; }
    }
}