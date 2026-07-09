using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class GraphConfigurationTest : ConfigurationTestsBase<GraphConfiguration>
{
    private GraphConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new GraphConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.Scope, Is.EqualTo("https://ericsson.sharepoint.com/.default"));
        Assert.That(_actual.AvaamoScope, Is.EqualTo("a00439c7-9683-4f8d-87a7-2d7dcaf71ae6/.default"));
        Assert.That(_actual.MicrosoftDefaultScope, Is.EqualTo("https://graph.microsoft.com/.default"));
    }
}