using System.Linq;
using System.Xml.Serialization;
using Ericsson.Core.Schedulers.Cision.Variables;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "File")]
    public class File
    {
        [XmlElement(ElementName = "Title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }

        private string _filename;
        [XmlElement(ElementName = "FileName")]
        public string FileName
        {
            get => _filename;
            set
            {
                _filename = value;
                ImageFile = CisionVariable.ImagesExtensions.Contains(value?.Split('.').LastOrDefault());
            }
        }

        [XmlIgnore]
        public bool ImageFile { get; set; }

        [XmlElement(ElementName = "Url")]
        public string Url { get; set; }

        [XmlAttribute(AttributeName = "CreateDateUtc")]
        public string CreateDateUtc { get; set; }

        [XmlAttribute(AttributeName = "Type")]
        public string Type { get; set; }

        [XmlAttribute(AttributeName = "IsMain")]
        public string IsMain { get; set; }
    }
}