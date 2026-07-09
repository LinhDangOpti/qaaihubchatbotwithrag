using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Quote")]
    public class Quote
    {
        [XmlText]
        public string Value { get; set; }

        #region Attributes
        [XmlAttribute(AttributeName = "Author")]
        public string Author { get; set; }
        #endregion
    }
}