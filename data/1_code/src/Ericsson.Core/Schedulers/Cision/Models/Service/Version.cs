using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Version")]
    public class Version
    {
        [XmlAttribute(AttributeName = "LangugeCode")]
        public string LangugeCode { get; set; }

        [XmlAttribute(AttributeName = "ReleaseId")]
        public string ReleaseId { get; set; }
    }
}