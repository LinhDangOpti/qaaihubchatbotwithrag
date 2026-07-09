using Microsoft.AspNetCore.Routing;
using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class RouteDictionaryExtensionsTests
{
    [Test]
    public void GetFlagValue_ShouldReturnTrue_WhenKeyExistsWithBoolTrue()
    {
        var routeValues = new RouteValueDictionary
        {
            { "IsPreview", true }
        };

        var result = routeValues.GetFlagValue("IsPreview");

        Assert.That(result, Is.True);
    }

    [Test]
    public void GetFlagValue_ShouldReturnFalse_WhenKeyExistsWithBoolFalse()
    {
        var routeValues = new RouteValueDictionary
        {
            { "IsPreview", false }
        };

        var result = routeValues.GetFlagValue("IsPreview");

        Assert.That(result, Is.False);
    }


    [Test]
    public void GetFlagValue_ShouldReturnNull_WhenValueIsNotBool()
    {
        var routeValues = new RouteValueDictionary
        {
            { "IsPreview", "true" }
        };

        var result = routeValues.GetFlagValue("IsPreview");

        Assert.That(result, Is.Null);
    }
}