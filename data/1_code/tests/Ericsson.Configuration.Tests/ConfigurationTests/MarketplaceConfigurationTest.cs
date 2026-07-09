using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class MarketplaceConfigurationTest : ConfigurationTestsBase<MarketplaceConfiguration>
{
    private MarketplaceConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new MarketplaceConfiguration(_configuration);
    }

    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("MarketplaceClientSecret");
        _propertiesOnPaaSPortal.Add("MarketplaceCategoryListFeed");
    }
    
    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.MarketplaceTokenUrl, Is.EqualTo("https://login.microsoftonline.com/92e84ceb-fbfd-47ab-be52-080c6b87953f/oauth2/v2.0/token"));
        Assert.That(_actual.MarketplaceScope, Is.EqualTo("7e2eee83-ceb0-419c-8133-555e2bfad739/.default"));
        Assert.That(_actual.MarketplacePartnerListFeed, Is.EqualTo("https://apigwy.ericsson.net/portfoliocommerce-marketplace/v1/partners?modifiedFrom={0}&pageStart={1}&itemsPerPage={2}"));
        Assert.That(_actual.MarketplaceProductListFeed, Is.EqualTo("https://apigwy.ericsson.net/portfoliocommerce-marketplace/v1/products?modifiedFrom={0}&pageStart={1}&itemsPerPage={2}"));
        Assert.That(_actual.MarketplaceSendRequestQuote, Is.EqualTo("https://apigwy.ericsson.net/portfoliocommerce-marketplace/v1/quotes"));
    }
}