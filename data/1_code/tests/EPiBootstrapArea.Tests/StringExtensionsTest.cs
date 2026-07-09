using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class StringExtensionsTests
{
    [Test]
    public void TryFormat_ShouldReturnFormattedString_WhenFormatIsValid()
    {
        // Arrange
        string format = "Hello {0}, today is {1:MMMM dd}";
        object[] args = { "Ericsson", new DateTime(2025, 6, 23) };

        // Act
        var result = format.TryFormat(args);

        // Assert
        Assert.That(result, Is.EqualTo("Hello Ericsson, today is June 23"));
    }

    [Test]
    public void TryFormat_ShouldReturnNull_WhenFormatIsInvalid()
    {
        // Arrange
        string format = "Hello {0} {1} {2}";
        object[] args = { "one", "two" }; // missing 1 argument → FormatException

        // Act
        var result = format.TryFormat(args);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void TryFormat_ShouldReturnNull_WhenFormatStringHasInvalidFormatSpecifiers()
    {
        // Arrange
        string format = "Value: {abc}"; // format error
        object[] args = { 123 };

        // Act
        var result = format.TryFormat(args);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void TryFormat_ShouldReturnOriginal_WhenNoPlaceholders()
    {
        // Arrange
        string format = "Just a static string with no placeholders.";

        // Act
        var result = format.TryFormat();

        // Assert
        Assert.That(result, Is.EqualTo(format));
    }
}