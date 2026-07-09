using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Keyword")]
    public class Keyword
    {
        [XmlElement(ElementName = "Value")]
        public string Value { get; set; }
    }
}