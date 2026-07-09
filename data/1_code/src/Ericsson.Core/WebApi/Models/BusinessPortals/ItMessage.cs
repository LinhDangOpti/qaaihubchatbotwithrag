using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(ElementName = "ItMessage", Namespace = "")]
    public class ItMessage
    {
        [XmlElement("item")]
        public List<MessageItem> Items { get; set; }
    }
}