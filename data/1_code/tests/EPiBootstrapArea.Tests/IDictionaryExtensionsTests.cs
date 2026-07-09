using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class IDictionaryExtensionsTests
{
    [Test]
    public void GetValueFromDictionary_BoolNullable_ShouldReturnTrue_WhenValueIsTrue()
    {
        var dict = new Dictionary<string, object> { { "Flag", true } };

        var result = dict.GetValueFromDictionary("Flag");

        Assert.That(result, Is.True);
    }

    [Test]
    public void GetValueFromDictionary_BoolNullable_ShouldReturnFalse_WhenValueIsFalse()
    {
        var dict = new Dictionary<string, object> { { "Flag", false } };

        var result = dict.GetValueFromDictionary("Flag");

        Assert.That(result, Is.False);
    }

    [Test]
    public void GetValueFromDictionary_BoolNullable_ShouldReturnNull_WhenValueIsNotBool()
    {
        var dict = new Dictionary<string, object> { { "Flag", "true" } };

        var result = dict.GetValueFromDictionary("Flag");

        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetValueFromDictionary_Generic_ShouldReturnValue_WhenCastIsValid()
    {
        var dict = new Dictionary<string, object> { { "Count", 123 } };

        var result = dict.GetValueFromDictionary<int>("Count");

        Assert.That(result, Is.EqualTo(123));
    }
}