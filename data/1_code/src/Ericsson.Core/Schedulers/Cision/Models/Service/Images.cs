using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Images")]
    public class Images
    {
        [XmlElement(ElementName = "Image")]
        public List<Image> Image { get; set; }
    }
}