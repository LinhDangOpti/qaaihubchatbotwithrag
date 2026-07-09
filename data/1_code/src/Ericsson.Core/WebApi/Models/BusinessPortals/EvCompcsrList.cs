using Ericsson.Core.WebApi.Models.BusinessPortals;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(ElementName = "EvCompcsrList", Namespace = "")]
    public class EvCompcsrList
    {
        [XmlElement("item")]
        public List<CsrItem> Items { get; set; }
    }
}