using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Keywords")]
    public class Keywords
    {
        [XmlElement(ElementName = "Keyword")]
        public List<Keyword> Keyword { get; set; }
    }
}