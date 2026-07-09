using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Video")]
    public class Video
    {
        #region Elements
        [XmlElement(ElementName = "Title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "PlayerUrl")]
        public string PlayerUrl { get; set; }

        [XmlElement(ElementName = "EmbedCode")]
        public string EmbedCode { get; set; }

        [XmlElement(ElementName = "ThumbnailUrl")]
        public string ThumbnailUrl { get; set; }
        #endregion

        #region Attributes
        [XmlAttribute(AttributeName = "CreateDateUtc")]
        public string CreateDateUtc { get; set; }

        [XmlAttribute(AttributeName = "Height")]
        public string Height { get; set; }

        [XmlAttribute(AttributeName = "Width")]
        public string Width { get; set; }
        #endregion
    }
}