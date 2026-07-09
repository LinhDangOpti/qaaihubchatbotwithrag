using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class AssetsConfigurationTest : ConfigurationTestsBase<AssetsConfiguration>
{
    private AssetsConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new AssetsConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.GlobalAssetsPath, Is.EqualTo("assets/global"));
        Assert.That(_actual.SiteAssetsPath, Is.EqualTo("assets/local"));
        Assert.That(_actual.ContentAssetsPath, Is.EqualTo("assets/content"));
    }
}