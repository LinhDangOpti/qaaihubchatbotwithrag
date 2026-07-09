using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.HeadingPlacement;
using Ericsson.Core.Models.Properties.HighlightedHeadingSize;
using Ericsson.Core.Models.Properties.HighlightedTheme;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class HighlightedTextBlockTests : BaseTest
{
    [Test]
    public void BackgroundColorField_ShouldHaveCorrectDefaultValue()
    {
        var highlightedTextBlock = new HighlightedTextBlock();
        highlightedTextBlock.SetDefaultValues(null);

        highlightedTextBlock.Theme.Should().Be(Global.Theme.Blue);
    }
    
    [Test]
    public void HeadingSizeField_ShouldHaveCorrectDefaultValue()
    {
        var highlightedTextBlock = new HighlightedTextBlock();
        highlightedTextBlock.SetDefaultValues(null);

        highlightedTextBlock.HeadingSize.Should().Be(Global.HeadingSize.H3);
    }
    
    [Test]
    public void BackgroundColorField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>
        {
            new() {Value = Global.Theme.Blue, Text = " Blue"},
            new() {Value = Global.Theme.Grey, Text = "Dark Gray"},
            new() {Value = Global.Theme.Purple, Text = "Purple"},
            new() {Value = Global.Theme.White, Text = "White"},
            new() {Value = Global.Theme.Yellow, Text = "Yellow"},
        };
        var highlightedTextBlock = new HighlightedTextBlock();
        
        // Assert selection items
        MethodHelper.VerifySelectionItems(
            typeof(HighlightedTextBlock),
            nameof(highlightedTextBlock.Theme),
            typeof(HighlightedThemeColorSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
    
    [Test]
    public void HeadingPlacementField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>
        {
            new() {Value = "heading-left", Text = "Left"},
            new() {Value = "", Text = "Top"}
        };
        var highlightedTextBlock = new HighlightedTextBlock();
        
        // Assert selection items
        MethodHelper.VerifySelectionItems(
            typeof(HighlightedTextBlock),
            nameof(highlightedTextBlock.HeadingPlacement),
            typeof(HeadingPlacementSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
    
    [Test]
    public void HeadingSizeField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>
        {
            new() {Value = Global.HeadingSize.H1, Text = "H1"},
            new() {Value = Global.HeadingSize.H2, Text = "H2"},
            new() {Value = Global.HeadingSize.H3, Text = "H3"},
        };
        var highlightedTextBlock = new HighlightedTextBlock();
        
        // Assert selection items
        MethodHelper.VerifySelectionItems(
            typeof(HighlightedTextBlock),
            nameof(highlightedTextBlock.HeadingSize),
            typeof(HighlightedHeadingSize),
            _extendedMetadata,
            expectedItems
        );
    }
}