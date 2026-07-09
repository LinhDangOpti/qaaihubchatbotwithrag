using Microsoft.AspNetCore.Html;
using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class HtmlAwareStringWriterTests
{
    [Test]
    public void Write_ShouldRenderHtmlContent_WhenObjectIsIHtmlContent()
    {
        // Arrange
        var htmlContent = new HtmlString("<strong>hello</strong>");
        var writer = new HtmlAwareStringWriter();

        // Act
        writer.Write(htmlContent);
        var result = writer.ToString();

        // Assert
        Assert.That(result, Is.EqualTo("<strong>hello</strong>"));
    }

    [Test]
    public void Write_ShouldCallBaseWrite_WhenObjectIsNotIHtmlContent()
    {
        // Arrange
        var writer = new HtmlAwareStringWriter();

        // Act
        writer.Write("plain text");
        var result = writer.ToString();

        // Assert
        Assert.That(result, Is.EqualTo("plain text"));
    }

    [Test]
    public void Write_ShouldHandleNullInput()
    {
        // Arrange
        var writer = new HtmlAwareStringWriter();

        // Act
        writer.Write((object)null);
        var result = writer.ToString();

        // Assert
        Assert.That(result, Is.EqualTo("")); // StringWriter treats null as empty
    }
}