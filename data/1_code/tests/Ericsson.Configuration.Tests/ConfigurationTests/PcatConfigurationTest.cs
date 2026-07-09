using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class PcatConfigurationTest: ConfigurationTestsBase<PcatConfiguration>
{
    private PcatConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new PcatConfiguration(_configuration);
    }

    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("PcatClientSecret");
    }
    
    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.PcatApiKey, Is.EqualTo("https://apigwy.ericsson.net/invoke/pub.apigateway.oauth2/getAccessToken"));
        Assert.That(_actual.PcatDetailApi, Is.EqualTo("https://apigwy.ericsson.net/catalog-structure/v1/category?code="));
        Assert.That(_actual.PcatStructureApi, Is.EqualTo("https://apigwy.ericsson.net/catalog-structure/v1/categories"));

    }
}