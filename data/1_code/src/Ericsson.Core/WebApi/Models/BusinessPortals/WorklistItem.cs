using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(ElementName = "item", Namespace = "")]
    public class WorklistItem
    {
        [XmlElement(ElementName = "AttrName")]
        public string AttrName { get; set; }

        [XmlElement(ElementName = "Sign")]
        public string Sign { get; set; }

        [XmlElement(ElementName = "Option")]
        public string Option { get; set; }

        [XmlElement(ElementName = "Low")]
        public string Low { get; set; }

        [XmlElement(ElementName = "High")]
        public string High { get; set; }
    }
}