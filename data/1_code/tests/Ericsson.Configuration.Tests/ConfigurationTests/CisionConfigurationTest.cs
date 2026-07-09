using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class CisionConfigurationTest : ConfigurationTestsBase<CisionConfiguration>
{
    private CisionConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new CisionConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.Endpoint,Is.EqualTo("http://publish.ne.cision.com/Subscription/Subscribe"));
        Assert.That(_actual.AllIdentifier,Is.EqualTo("8e4ff10347"));
        Assert.That(_actual.RegulatoryIdentifier,Is.EqualTo("5b7309db14"));
        Assert.That(_actual.SubscribeForLanguage,Is.EqualTo("en"));
        Assert.That(_actual.ReplyLanguage,Is.EqualTo("en"));
    }
}