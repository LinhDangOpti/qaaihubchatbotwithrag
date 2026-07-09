using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(ElementName = "EvMycsrList", Namespace = "")]
    public class EvMycsrList
    {
        [XmlElement("item")]
        public List<CsrItem> Items { get; set; }
    }
}