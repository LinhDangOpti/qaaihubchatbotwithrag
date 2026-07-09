using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class UtmConfigurationTest : ConfigurationTestsBase<UtmConfiguration>
{
    private UtmConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new UtmConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.Twitter,
            Is.EqualTo("utm_source=Twitter%26utm_medium=social_organic%26utm_campaign=dotcom_social_sharing"));
        Assert.That(_actual.Facebook,
            Is.EqualTo("utm_source=Facebook%26utm_medium=social_organic%26utm_campaign=dotcom_social_sharing"));
        Assert.That(_actual.LinkedIn,
            Is.EqualTo("utm_source%3DLinkedIn%26utm_medium%3Dsocial_organic%26utm_campaign%3Ddotcom_social_sharing"));
        Assert.That(_actual.Mail,
            Is.EqualTo("utm_source=Mail%26utm_medium=social_organic%26utm_campaign=dotcom_social_sharing"));
    }
}