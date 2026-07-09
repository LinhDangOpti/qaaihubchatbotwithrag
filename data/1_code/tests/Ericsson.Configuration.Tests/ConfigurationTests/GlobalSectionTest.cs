using Ericsson.Configuration.Global;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class GlobalSectionTest : ConfigurationTestsBase<GlobalSection>
{
    private GlobalSection _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new GlobalSection(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.DontShowInFeedsCategory, Is.EqualTo("DontShowInFeeds"));
        Assert.That(_actual.AllowedWebApiHosts,
            Is.EqualTo("b5473234;corporate-mvc.dev.comprend.com;ericsson.dev.comprend.com"));
    }
}