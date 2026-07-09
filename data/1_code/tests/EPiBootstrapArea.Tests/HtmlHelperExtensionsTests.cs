using EPiServer.Core;
using EPiServer.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class HtmlHelperExtensionsTests
{
    private Mock<IHtmlHelper> _htmlHelperMock;
    private ViewDataDictionary _viewData;

    [SetUp]
    public void SetUp()
    {
        _viewData = new ViewDataDictionary(new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(), new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary());
        var viewContext = new ViewContext { ViewData = _viewData };

        _htmlHelperMock = new Mock<IHtmlHelper>();
        _htmlHelperMock.Setup(h => h.ViewContext).Returns(viewContext);
        _htmlHelperMock.Setup(h => h.ViewData).Returns(_viewData);
    }

    [Test]
    public void GetFlagValueFromViewData_ShouldReturnTrue_WhenValueIsTrue()
    {
        _viewData["SomeFlag"] = true;

        var result = _htmlHelperMock.Object.GetFlagValueFromViewData("SomeFlag");

        Assert.That(result, Is.True);
    }

    [Test]
    public void GetFlagValueFromViewData_ShouldReturnNull_WhenValueIsNotBool()
    {
        _viewData["SomeFlag"] = "not-a-bool";

        var result = _htmlHelperMock.Object.GetFlagValueFromViewData("SomeFlag");

        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetValueFromViewData_ShouldReturnValue_WhenKeyExists()
    {
        _viewData["SomeKey"] = "some-value";

        var result = _htmlHelperMock.Object.GetValueFromViewData("SomeKey");

        Assert.That(result, Is.EqualTo("some-value"));
    }

    [Test]
    public void GetDisplayOption_ShouldReturnDisplayOption_WhenKeyExists()
    {
        var displayOption = new DisplayOption { Tag = "col-6" };
        _viewData[Constants.CurrentDisplayOptionKey] = displayOption;

        var result = _htmlHelperMock.Object.GetDisplayOption(Mock.Of<ContentData>());

        Assert.That(result, Is.EqualTo(displayOption));
    }

    [Test]
    public void GetDisplayOption_ShouldReturnNull_WhenKeyDoesNotExist()
    {
        var result = _htmlHelperMock.Object.GetDisplayOption(Mock.Of<ContentData>());

        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetDisplayOption_ShouldThrow_WhenHtmlHelperIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            HtmlHelperExtensions.GetDisplayOption(null, Mock.Of<ContentData>());
        });
    }

    [Test]
    public void GetDisplayOption_ShouldThrow_WhenContentIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            _htmlHelperMock.Object.GetDisplayOption(null);
        });
    }

    [Test]
    public void BlockIndex_ShouldReturnCorrectIndex_WhenValueExists()
    {
        _viewData[Constants.BlockIndexViewDataKey] = 3;

        var result = _htmlHelperMock.Object.BlockIndex();

        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public void BlockIndex_ShouldReturnMinusOne_WhenKeyMissing()
    {
        var result = _htmlHelperMock.Object.BlockIndex();

        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void GetBlockUnitWidth_ShouldReturnValue_WhenKeyExists()
    {
        _viewData[Constants.BlockUnitWidth] = 8;

        var result = _htmlHelperMock.Object.GetBlockUnitWidth(Mock.Of<ContentData>());

        Assert.That(result, Is.EqualTo(8));
    }

    [Test]
    public void GetBlockUnitWidth_ShouldReturn12_WhenKeyMissing()
    {
        var result = _htmlHelperMock.Object.GetBlockUnitWidth(Mock.Of<ContentData>());

        Assert.That(result, Is.EqualTo(12));
    }

    [Test]
    public void GetBlockUnitWidth_ShouldThrow_WhenHtmlHelperIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            HtmlHelperExtensions.GetBlockUnitWidth(null, Mock.Of<ContentData>());
        });
    }

    [Test]
    public void GetBlockUnitWidth_ShouldThrow_WhenContentIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            _htmlHelperMock.Object.GetBlockUnitWidth(null);
        });
    }
}