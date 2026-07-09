using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class ConfigurationContextTests
{
    [SetUp]
    public void SetUp()
    {
        // Reset to default before each test (if needed)
        ConfigurationContext.Setup(config =>
        {
            config.RowSupportEnabled = false;
            config.FeaturedContentEnabled = false;
            config.AutoAddRow = false;
            config.DisableBuiltinDisplayOptions = false;
            config.CustomDisplayOptions.Clear();
        });
    }

    [Test]
    public void Current_ShouldBeSingletonInstance()
    {
        var instance1 = ConfigurationContext.Current;
        var instance2 = ConfigurationContext.Current;

        Assert.That(instance1, Is.SameAs(instance2));
    }

    [Test]
    public void Setup_ShouldApplyConfiguration()
    {
        // Act
        ConfigurationContext.Setup(config =>
        {
            config.RowSupportEnabled = true;
            config.FeaturedContentEnabled = true;
            config.AutoAddRow = true;
            config.DisableBuiltinDisplayOptions = true;
            config.CustomDisplayOptions.Add(new DisplayModeFallback { Tag = "custom", LargeScreenWidth = 6 });
        });

        // Assert
        var configContext = ConfigurationContext.Current;
        Assert.That(configContext.RowSupportEnabled, Is.True);
        Assert.That(configContext.FeaturedContentEnabled, Is.True);
        Assert.That(configContext.AutoAddRow, Is.True);
        Assert.That(configContext.DisableBuiltinDisplayOptions, Is.True);
        Assert.That(configContext.CustomDisplayOptions, Has.Count.EqualTo(1));
        Assert.That(configContext.CustomDisplayOptions.First().Tag, Is.EqualTo("custom"));
    }

    [Test]
    public void Setup_ShouldDoNothing_WhenCallbackIsNull()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => ConfigurationContext.Setup(null));
    }
}