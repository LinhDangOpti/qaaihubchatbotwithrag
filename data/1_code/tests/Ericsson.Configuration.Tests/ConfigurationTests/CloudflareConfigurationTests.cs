using System.Collections.Generic;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class CloudflareConfigurationTests : ConfigurationTestsBase<CloudflareConfiguration>
{
    private CloudflareConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new CloudflareConfiguration(_configuration);
    }

    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("Token");
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        // Assert
        Assert.That(_actual.PurgeEnabled, Is.True);

        var domainDictionaryExpect = new Dictionary<string, string>
        {
            { "www.ericsson.com", "342b6f71ee4f9bcacf8b75f5a365d3b4" },
            { "wcm.ericsson.net", "8e68d739d9ab5ad8d9b2691c3cf0df4d" },
            { "www.ericsson.ca", "0e0568d868e8901d0ff7215e06829df7" },
            { "ca.wcm.ericsson.net", "8e68d739d9ab5ad8d9b2691c3cf0df4d" },
            { "www.ericssonlg.com", "e125033891cbdab01aaa309fd3227591" },
            { "kr.wcm.ericsson.net", "8e68d739d9ab5ad8d9b2691c3cf0df4d" },
            { "ericssonfederaltechnologiesgroup.com", "b4ccb62f1010031673ae482a64db69b2" },
            { "www.6gutforum.org", "47b2449a872dd266e522a903b232b5c8" },
            { "mediabank.ericsson.net", "843672d94804dfb1536b1bb9c463443d" }
        };

        Assert.That(_actual.Zones, Is.EquivalentTo(domainDictionaryExpect));
    }
}