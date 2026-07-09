using System.Linq;
using Ericsson.Configuration.CachingRules;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class CachingRuleSectionTest : ConfigurationTestsBase<CachingRuleSection>
{
    private CachingRuleSection _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new CachingRuleSection(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.DefaultTimeSpanSeconds, Is.EqualTo(60));

        Assert.That(_actual.Rules.Single(r => r.Name == "UserInfo").TimeSpanSeconds, Is.EqualTo(30));
        Assert.That(_actual.Rules.Single(r => r.Name == "UserInfo").TimeoutType, Is.EqualTo("Absolute"));

        Assert.That(_actual.Rules.Single(r => r.Name == "FindResults").TimeSpanSeconds, Is.EqualTo(60));
        Assert.That(_actual.Rules.Single(r => r.Name == "FindResults").TimeoutType, Is.EqualTo("Absolute"));

        Assert.That(_actual.Rules.Single(r => r.Name == "ResponsiveImageBlobs").TimeSpanSeconds, Is.EqualTo(1728000));
        Assert.That(_actual.Rules.Single(r => r.Name == "ResponsiveImageBlobs").TimeoutType, Is.EqualTo("Absolute"));

        Assert.That(_actual.Rules.Single(r => r.Name == "ResponsiveImageImagesize").TimeSpanSeconds, Is.EqualTo(6000));
        Assert.That(_actual.Rules.Single(r => r.Name == "ResponsiveImageImagesize").TimeoutType, Is.EqualTo("Absolute"));

        Assert.That(_actual.Rules.Single(r => r.Name == "ResponsiveImageMarkup").TimeSpanSeconds, Is.EqualTo(1728000));
        Assert.That(_actual.Rules.Single(r => r.Name == "ResponsiveImageMarkup").TimeoutType, Is.EqualTo("Absolute"));

        Assert.That(_actual.Rules.Single(r => r.Name == "PcatImportData").TimeSpanSeconds, Is.EqualTo(2592000));
        Assert.That(_actual.Rules.Single(r => r.Name == "PcatImportData").TimeoutType, Is.EqualTo("Absolute"));

        Assert.That(_actual.Rules.Single(r => r.Name == "LastestEvents").TimeSpanSeconds, Is.EqualTo(60));
        Assert.That(_actual.Rules.Single(r => r.Name == "LastestEvents").TimeoutType, Is.EqualTo("Absolute"));
    }
}