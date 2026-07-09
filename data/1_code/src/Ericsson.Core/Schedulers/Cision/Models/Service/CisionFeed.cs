using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Releases")]
    public class CisionFeed
    {
        [XmlElement(ElementName = "Release")]
        public List<Release> Releases { get; set; }

        [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsi { get; set; }

        [XmlAttribute(AttributeName = "schemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string SchemaLocation { get; set; }

        [XmlAttribute(AttributeName = "PageIndex")]
        public string PageIndex { get; set; }

        [XmlAttribute(AttributeName = "PageSize")]
        public string PageSize { get; set; }

        [XmlAttribute(AttributeName = "TotalHits")]
        public string TotalHits { get; set; }

        [XmlAttribute(AttributeName = "SearchTime")]
        public string SearchTime { get; set; }
    }
}