using System.Text;
using System.Xml;
using Ericsson.Core.Helpers;
using Ericsson.Core.Tests.Models;

namespace Ericsson.Core.Tests.Extensions;

public class XmlExtensionsTests
{
    private Person _person;
    private const string ExpectedXml =
        @"<Person xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
  <Name>Alice</Name>
  <Age>30</Age>
</Person>";

    [SetUp]
    public void Setup()
    {
        _person = new Person
        {
            Name = "Alice",
            Age = 30
        };
    }

    [Test]
    public void ToXmlString_Should_Serialize_Object_To_Xml_String()
    {
        // Act
        var xml = _person.ToXmlString();

        // Assert
        Assert.IsNotNull(xml);
        Assert.That(xml, Is.EqualTo(ExpectedXml));
    }

    [Test]
    public void ToXml_Should_Serialize_Object_With_Xml_Writer()
    {
        // Arrange
        var sb = new StringBuilder();
        using var writer = XmlWriter.Create(sb, new XmlWriterSettings {OmitXmlDeclaration = true, Indent = true});

        // Act
        _person.ToXml(writer);
        // ensure the writer writes to the StringBuilder
        writer.Flush();
        var xml = sb.ToString();

        // Assert
        Assert.IsNotNull(xml);
        Assert.That(xml, Is.EqualTo(ExpectedXml));
    }

    [Test]
    public void XmlDeserializeFromString_Should_Deserialize_Xml_To_Object()
    {
        // Act
        var xml = _person.ToXmlString();
        var deserialized = xml.XmlDeserializeFromString(typeof(Person));

        // Assert
        Assert.IsNotNull(deserialized);
        Assert.That(((Person) deserialized).Name, Is.EqualTo(_person.Name));
        Assert.That(((Person) deserialized).Age, Is.EqualTo(_person.Age));
    }

    [Test]
    public void ToXmlString_Should_Include_Namespaces()
    {
        // Arrange
        var namespaces = new Dictionary<string, string> {{"ns", "http://example.com/ns"}};
        var expectedXml = @"<Person xmlns:ns=""http://example.com/ns"">
  <Name>Alice</Name>
  <Age>30</Age>
</Person>";

        // Act
        var xml = _person.ToXmlString(namespaces);

        // Assert
        Assert.IsNotNull(xml);
        Assert.That(xml, Is.EqualTo(expectedXml));
    }

    [Test]
    public void XmlDeserializeFromString_Should_Throw_Exception_When_Xml_Is_Invalid()
    {
        //Arrange
        var invalidXml = "<Person><Name>Alice</Name><Age>30</Age>";

        //Assert
        Assert.Throws<InvalidOperationException>(() => invalidXml.XmlDeserializeFromString(typeof(Person)));
    }

    [Test]
    public void XmlDeserializeFromString_Should_Throw_Invalid_Operation_Exception_When_Type_Is_Wrong()
    {
        //Act
        var validXml = _person.ToXmlString();

        //Assert
        Assert.Throws<InvalidOperationException>(() => validXml.XmlDeserializeFromString(typeof(int)));
    }
}