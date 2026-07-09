using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class CmsEditorPluginConfigurationTest : ConfigurationTestsBase<CmsEditorPluginConfiguration>
{
    private CmsEditorPluginConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new CmsEditorPluginConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        var allowedRoles = _actual.PluginConfigs["CacheManagement"].AllowedRoles;
        string[] expectRoles = {   
            "agency-hub-analytics",
            "agency-hub-web",
            "agency-hub-design" };
        Assert.That(allowedRoles, Is.EquivalentTo(expectRoles));
    }
}