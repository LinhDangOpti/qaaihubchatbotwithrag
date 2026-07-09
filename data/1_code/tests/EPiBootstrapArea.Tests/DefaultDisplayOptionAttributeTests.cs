using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class DefaultDisplayOptionAttributeTests
{
    [Test]
    public void Constructor_ShouldSetDisplayOption_WhenValidInput()
    {
        // Arrange
        var displayOption = "full-width";

        // Act
        var attribute = new DefaultDisplayOptionAttribute(displayOption);

        // Assert
        Assert.That(attribute.DisplayOption, Is.EqualTo(displayOption));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Constructor_ShouldThrowArgumentNullException_WhenInputIsNullOrWhitespace(string input)
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentNullException>(() => new DefaultDisplayOptionAttribute(input));
        Assert.That(ex.ParamName, Is.EqualTo("displayOption"));
    }
}