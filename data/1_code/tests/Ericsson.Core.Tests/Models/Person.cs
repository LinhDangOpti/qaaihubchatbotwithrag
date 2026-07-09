using System.Xml.Serialization;

namespace Ericsson.Core.Tests.Models;

[XmlRoot("Person")]
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}