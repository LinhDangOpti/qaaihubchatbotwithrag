using System.Collections.Generic;
using System.Linq;
using Ericsson.Configuration.ResponsiveImages;
using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class ResponsiveImageSectionTest : ConfigurationTestsBase<ResponsiveImageSection>
{
    private ResponsiveImageSection _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new ResponsiveImageSection(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        // for image-wide-25        
        Assert.That(_actual.ImageTypes.Single(r => r.Name == "image-wide-25").AspectWidth, Is.EqualTo(16));
        Assert.That(_actual.ImageTypes.Single(r => r.Name == "image-wide-25").AspectHeight, Is.EqualTo(9));

        var actualViewportsForImageWide25 =
            _actual.ImageTypes.Single(r => r.Name == "image-wide-25").Viewports.ToList();

        var expectedViewportsForImageWide25 = ExpectViewportsForImageWide25();

        for (var i = 0; i < expectedViewportsForImageWide25.Count; i++)
        {
            Assert.That(actualViewportsForImageWide25[i].Media, Is.EqualTo(expectedViewportsForImageWide25[i].Media));
            Assert.That(actualViewportsForImageWide25[i].Width, Is.EqualTo(expectedViewportsForImageWide25[i].Width));
            Assert.That(actualViewportsForImageWide25[i].Desktop,
                Is.EqualTo(expectedViewportsForImageWide25[i].Desktop));
        }

        // for image-wide-33         
        var actualViewportsForImageWide33 =
            _actual.ImageTypes.Single(r => r.Name == "image-wide-33").Viewports.ToList();

        var expectedViewportsForImageWide33 = ExpectViewportsForImageWide33();

        for (var i = 0; i < expectedViewportsForImageWide33.Count; i++)
        {
            Assert.That(actualViewportsForImageWide33[i].Media, Is.EqualTo(expectedViewportsForImageWide33[i].Media));
            Assert.That(actualViewportsForImageWide33[i].Width, Is.EqualTo(expectedViewportsForImageWide33[i].Width));
            Assert.That(actualViewportsForImageWide33[i].Desktop,
                Is.EqualTo(expectedViewportsForImageWide33[i].Desktop));
        }
    }

    private List<ViewportElement> ExpectViewportsForImageWide25()
    {
        return new List<ViewportElement>
        {
            new()
            {
                Media = "(max-width: 479px)",
                Width = 100,
                Desktop = false
            },
            new()
            {
                Media = "(min-width: 480px) and (max-width: 1199px)",
                Width = 50,
                Desktop = false
            },
            new()
            {
                Media = "(min-width: 1200px) and (max-width: 1919px)",
                Width = 25,
                Desktop = true
            },
            new()
            {
                Media = "(min-width: 1920px) and (max-width: 2559px)",
                Width = 18,
                Desktop = true
            },
            new()
            {
                Media = "(min-width: 2560px)",
                Width = 14,
                Desktop = true
            }
        };
    }

    private List<ViewportElement> ExpectViewportsForImageWide33()
    {
        return new List<ViewportElement>
        {
            new()
            {
                Media = "(max-width: 479px)",
                Width = 100,
                Desktop = false
            },
            new()
            {
                Media = "(min-width: 480px) and (max-width: 1199px)",
                Width = 50,
                Desktop = false
            },
            new()
            {
                Media = "(min-width: 1200px) and (max-width: 1919px)",
                Width = 33,
                Desktop = true
            },
            new()
            {
                Media = "(min-width: 1920px) and (max-width: 2559px)",
                Width = 25,
                Desktop = true
            },
            new()
            {
                Media = "(min-width: 2560px)",
                Width = 18,
                Desktop = true
            }
        };
    }
}