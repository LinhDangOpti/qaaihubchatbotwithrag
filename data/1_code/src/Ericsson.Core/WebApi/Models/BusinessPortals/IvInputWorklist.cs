using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(ElementName = "IvInputWorklist", Namespace = "")]
    public class IvInputWorklist
    {
        [XmlElement("item")]
        public WorklistItem Item { get; set; }
    }
}