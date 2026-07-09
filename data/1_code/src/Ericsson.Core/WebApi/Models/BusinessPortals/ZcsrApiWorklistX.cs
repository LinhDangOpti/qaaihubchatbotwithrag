using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(Namespace = "urn:sap-com:document:sap:soap:functions:mc-style", ElementName = "ZcsrApiWorklistX")]
    public class ZcsrApiWorklistX
    {
        [XmlElement(ElementName = "ItMessage", Namespace = "")]
        public ItMessage ItMessage { get; set; }

        [XmlElement(ElementName = "IvInputWorklist", Namespace = "")]
        public IvInputWorklist IvInputWorklist { get; set; }

        [XmlElement(ElementName = "IvMaxhits", Namespace = "")]
        public int? IvMaxhits { get; set; }
    }
}