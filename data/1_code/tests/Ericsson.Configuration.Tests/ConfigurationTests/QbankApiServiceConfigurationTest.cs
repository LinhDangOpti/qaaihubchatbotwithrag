using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class QbankApiServiceConfigurationTest: ConfigurationTestsBase<QbankApiServiceConfiguration>
{
    private QbankApiServiceConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new QbankApiServiceConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.GeometriesEndpoint, Is.EqualTo("v1/media.json/{0}/geometries"));
    }
}