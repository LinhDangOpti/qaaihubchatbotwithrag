using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "EmbeddedItem")]
    public class EmbeddedItem
    {
        #region Elements
        [XmlElement(ElementName = "Title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "EmbedCode")]
        public string EmbedCode { get; set; }

        [XmlElement(ElementName = "ThumbnailUrl")]
        public string ThumbnailUrl { get; set; }

        [XmlElement(ElementName = "LargeThumbnailUrl")]
        public string LargeThumbnailUrl { get; set; }

        [XmlArray(ElementName = "Keywords")]
        public List<Keyword> Keywords { get; set; }
        #endregion

        #region Attributes
        [XmlAttribute(AttributeName = "CreateDateUtc")]
        public string CreateDateUtc { get; set; }

        [XmlAttribute(AttributeName = "EmbedHost")]
        public string EmbedHost { get; set; }
        #endregion
    }
}