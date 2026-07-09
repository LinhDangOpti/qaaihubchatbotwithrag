using System;
using Ericsson.Configuration.SsoSettings;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class SsoSettingsSectionTest: ConfigurationTestsBase<SsoSettingsSection>
{
    private SsoSettingsSection _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new SsoSettingsSection(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.SsoEnabled, Is.True);
        Assert.That(_actual.OpenIdConnectCookieExpiration, Is.EqualTo(TimeSpan.Parse("08:00:00")));
        Assert.That(_actual.AADInstance, Is.EqualTo("https://login.microsoftonline.com/{0}"));
        Assert.That(_actual.CallbackPath, Is.EqualTo("/signin-oidc"));
        Assert.That(_actual.Scope, Is.EqualTo("email"));
    }
}