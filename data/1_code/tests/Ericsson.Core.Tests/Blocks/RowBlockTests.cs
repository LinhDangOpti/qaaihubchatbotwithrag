using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories.Styles;
using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class RowBlockTests : BaseTest
{
    [Test]
    public void StorytellingHeroField_ShouldNotCheckedByDefault()
    {
        var rowBlock = new OneColumnContainerBlock();
        rowBlock.SetDefaultValues(null);

        rowBlock.IsStorytellingHero.Should().BeFalse();
    }

    [Test]
    public void FullWidthContainerField_ShouldNotCheckedByDefault()
    {
        var rowBlock = new OneColumnContainerBlock();
        rowBlock.SetDefaultValues(null);

        rowBlock.IsFullWidth.Should().BeFalse();
    }

    [Test]
    public void ContentAlignmentField_ShouldHaveCorrectDefaultValue()
    {
        var oneColumnContainerBlock = new OneColumnContainerBlock();
        oneColumnContainerBlock.SetDefaultValues(null);

        oneColumnContainerBlock.StyleHorizontalJustifyContent.Should().Be(Global.JustifyLeft);
    }

    [Test]
    public void ContentAlignmentField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>()
        {
            new() { Text = "Left", Value = Global.JustifyLeft },
            new() { Text = "Center", Value = Global.JustifyCenter },
            new() { Text = "Right", Value = Global.JustifyRight }
        };

        MethodHelper.VerifySelectionItems(
            typeof(OneColumnContainerBlock),
            nameof(OneColumnContainerBlock.StyleHorizontalJustifyContent),
            typeof(HorizontalJustifyContentSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
}