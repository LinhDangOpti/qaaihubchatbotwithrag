using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class EridocConfigurationTest : ConfigurationTestsBase<EridocConfiguration>
{
    private EridocConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new EridocConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.DocumentDetails,
            Is.EqualTo("https://erid2rest.ericsson.net/d2rest/repositories/eridoca/objects/{0}?skipSSO=true"));
        Assert.That(_actual.DownloadDocument,
            Is.EqualTo(
                "https://erid2rest.ericsson.net/d2rest/repositories/eridoca/objects/{0}/content-media?format=pdf&page=0&skipSSO=true"));
        Assert.That(_actual.DocumentDetailsByDocumentNo,
            Is.EqualTo(
                "https://erid2rest.ericsson.net/d2rest/repositories/eridoca/eridocument?document-number={0}&page=0&skipSSO=true&version=APPROVED"));
        Assert.That(_actual.DownloadDocumentByDocumentNo,
            Is.EqualTo(
                "https://erid2rest.ericsson.net/d2rest/repositories/eridoca/eridocument/download?document-number={0}&format=pdf&page=0&skipSSO=true&version=APPROVED"));
    }
}