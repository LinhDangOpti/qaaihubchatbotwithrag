using Ericsson.Configuration.Search;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class GstSectionTest : ConfigurationTestsBase<GstSection>
{
    private GstSection _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new GstSection(_configuration);
    }

    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("ClientSecret");
    }
    
    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.SearchUrl,
            Is.EqualTo("https://apigwy.ericsson.net/globalsearch/v2/app/www/controller/searchers/controllername/default"));
        Assert.That(_actual.ClickBackendUrl,
            Is.EqualTo("https://apigwy.ericsson.net/globalsearch/v2/app/www/controller/searchers/controllername/default"));
        Assert.That(_actual.AutocompleteUrl,
            Is.EqualTo("https://apigwy.ericsson.net/globalsearch/v2/app/www/controller/completers/controllername/typeahead"));
        Assert.That(_actual.Referrer, Is.EqualTo("www.ericsson.com"));
        Assert.That(_actual.UseAutocomplete, Is.True);
        Assert.That(_actual.CpiUsername, Is.EqualTo("cpi"));
        Assert.That(_actual.CpiPassword, Is.EqualTo("cpi"));
    }
}