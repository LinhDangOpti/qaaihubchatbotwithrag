using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(ElementName = "item", Namespace = "")]
    public class MessageItem
    {
        [XmlElement(ElementName = "MessageType")]
        public string MessageType { get; set; }

        [XmlElement(ElementName = "Message")]
        public string Message { get; set; }
    }
}