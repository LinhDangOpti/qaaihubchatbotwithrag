using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "ExternalLink")]
    public class ExternalLink
    {
        #region Attributes
        [XmlAttribute(AttributeName = "Title")]
        public string Title { get; set; }
        [XmlAttribute(AttributeName = "Url")]
        public string Url { get; set; }
        #endregion
    }
}