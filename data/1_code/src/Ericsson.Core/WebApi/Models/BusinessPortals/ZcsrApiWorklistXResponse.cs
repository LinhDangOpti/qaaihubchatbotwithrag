using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot(ElementName= "ZcsrApiWorklistXResponse", Namespace= "urn:sap-com:document:sap:soap:functions:mc-style")]
    public class ZcsrApiWorklistXResponse
    {
        [XmlElement(ElementName = "EvCompcsrList", Namespace = "")]
        public EvCompcsrList EvCompcsrList { get; set; }

        [XmlElement(ElementName = "EvMycsrList", Namespace = "")]
        public EvMycsrList EvMycsrList { get; set; }

        [XmlElement(ElementName = "ItMessage", Namespace = "")]
        public ItMessage ItMessage { get; set; }

        [XmlAttribute(AttributeName = "n0", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string N0 { get; set; }

    }
}