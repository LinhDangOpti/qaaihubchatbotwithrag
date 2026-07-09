using System;
using Ericsson.Configuration.Authentication;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class JwtOptionsTest : ConfigurationTestsBase<JwtOptions>
{
    private JwtOptions _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new JwtOptions(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.Audience, Is.EqualTo("http://localhost"));
        Assert.That(_actual.ExpiredTime, Is.EqualTo(TimeSpan.FromMinutes(10)));
    }
}