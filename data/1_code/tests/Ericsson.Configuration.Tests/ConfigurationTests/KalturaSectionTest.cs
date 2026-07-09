using Ericsson.Configuration.Kaltura;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class KalturaSectionTest : ConfigurationTestsBase<KalturaSection>
{
    private KalturaSection _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new KalturaSection(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.PartnerId, Is.EqualTo(1614541));
        Assert.That(_actual.UserId, Is.EqualTo("dotcom.ad@ericsson.com"));
        Assert.That(_actual.StartWidgetSessionUrl,
            Is.EqualTo("https://www.kaltura.com/api_v3/service/session/action/startWidgetSession"));
        Assert.That(_actual.GetMediaUrl, Is.EqualTo("https://www.kaltura.com/api_v3/service/media/action/get"));
    }
}