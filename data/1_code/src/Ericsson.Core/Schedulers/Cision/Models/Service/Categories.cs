using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Categories")]
    public class Categories
    {
        [XmlElement(ElementName = "Category")]
        public List<Category> Category { get; set; }
    }
}