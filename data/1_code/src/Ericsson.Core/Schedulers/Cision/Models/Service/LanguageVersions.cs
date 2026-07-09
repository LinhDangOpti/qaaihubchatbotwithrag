using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "LanguageVersions")]
    public class LanguageVersions
    {
        [XmlElement(ElementName = "Version")]
        public Version Version { get; set; }

        [XmlAttribute(AttributeName = "CommonId")]
        public string CommonId { get; set; }
    }
}