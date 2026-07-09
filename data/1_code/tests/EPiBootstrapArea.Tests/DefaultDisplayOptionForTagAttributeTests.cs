using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class DefaultDisplayOptionForTagAttributeTests
{
    [Test]
    public void Constructor_Should_Set_Properties_Correctly()
    {
        // Arrange
        var tag = "wide";
        var displayOption = "full";

        // Act
        var attr = new DefaultDisplayOptionForTagAttribute(tag, displayOption);

        // Assert
        Assert.That(attr.Tag, Is.EqualTo(tag));
        Assert.That(attr.DisplayOption, Is.EqualTo(displayOption));
    }

    [Test]
    public void Constructor_Should_Throw_When_Tag_Is_NullOrWhiteSpace()
    {
        // Arrange
        var displayOption = "full";

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new DefaultDisplayOptionForTagAttribute(null, displayOption));
        Assert.Throws<ArgumentNullException>(() => new DefaultDisplayOptionForTagAttribute("", displayOption));
        Assert.Throws<ArgumentNullException>(() => new DefaultDisplayOptionForTagAttribute("   ", displayOption));
    }

    [Test]
    public void Constructor_Should_Throw_When_DisplayOption_Is_NullOrWhiteSpace()
    {
        // Arrange
        var tag = "wide";

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new DefaultDisplayOptionForTagAttribute(tag, null));
        Assert.Throws<ArgumentNullException>(() => new DefaultDisplayOptionForTagAttribute(tag, ""));
        Assert.Throws<ArgumentNullException>(() => new DefaultDisplayOptionForTagAttribute(tag, "   "));
    }
}