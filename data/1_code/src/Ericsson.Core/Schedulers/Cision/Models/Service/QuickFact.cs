using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "QuickFact")]
    public class QuickFact
    {
        [XmlText]
        public string Value { get; set; }
    }
}