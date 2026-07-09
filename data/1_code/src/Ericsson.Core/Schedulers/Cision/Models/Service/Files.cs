using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Files")]
    public class Files
    {
        [XmlElement(ElementName = "File")]
        public File File { get; set; }
    }
}