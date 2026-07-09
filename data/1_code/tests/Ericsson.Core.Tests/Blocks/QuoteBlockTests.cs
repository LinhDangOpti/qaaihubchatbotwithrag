using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories.Styles;
using Ericsson.Core.Models.Blocks.Quote;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class QuoteBlockTests : BaseTest
{
    [Test]
    public void MediaPlacementField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItem = new List<QuoteSelectionFactory.SelectItemExtend>()
        {
            new() { Text = "Left", Value = "media-left" },
            new() { Text = "Right", Value = "media-right", IsDefault = true },
        };

        MethodHelper.VerifySelectionItems(
            typeof(QuoteBlock),
            nameof(QuoteBlock.MediaPosition),
            typeof(QuoteSelectionFactory.QuoteMediaPositionFactory),
            _extendedMetadata,
            expectedItem
        );
    }
    
    [Test]
    public void BackgroundColorField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItem = new List<QuoteSelectionFactory.SelectItemExtend>()
        {
            new() { Text = "Dark Gray", Value = "bg-almost-black" },
            new(){ Text = "Blue", Value = "bg-blue", IsDefault = true },
            new() { Text = "Dark Blue", Value = "bg-dark-blue" },
            new() { Text = "Green", Value = "bg-green" },
            new() { Text = "Orange", Value = "bg-orange" },
            new() { Text = "Purple", Value = "bg-purple" },
        };

        MethodHelper.VerifySelectionItems(
            typeof(QuoteBlock),
            nameof(QuoteBlock.BackgroundColor),
            typeof(QuoteSelectionFactory.QuoteBackgroundFactory),
            _extendedMetadata,
            expectedItem
        );
    }
    
    [Test]
    public void BackgroundColorField_ShouldHaveCorrectDefaultValue()
    {
        const string expectedValue = "bg-blue";
        var quoteBlock = new QuoteBlock();
        quoteBlock.SetDefaultValues(null);

        quoteBlock.BackgroundColor.Should().Be(expectedValue);
    }
    
    [Test]
    public void MediaPlacementField_ShouldHaveCorrectDefaultValue()
    {
        const string expectedValue = "media-right";
        var quoteBlock = new QuoteBlock();
        quoteBlock.SetDefaultValues(null);

        quoteBlock.MediaPosition.Should().Be(expectedValue);
    }
    
    [Test]
    public void FadeEffectField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>()
        {
            new() { Text = "--none--", Value = "" },
            new() { Text = "Fade in", Value = "strtl-animate"  }
        };

        MethodHelper.VerifySelectionItems(
            typeof(QuoteBlock),
            nameof(QuoteBlock.StyleAnimation),
            typeof(AnimationSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
    
    [Test]
    public void OrientationField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>()
        {
            new() { Text = "--none--", Value = "" },
            new() { Text = "Up", Value = "up"  },
            new() { Text = "Down", Value = "down"  },
            new() { Text = "Left", Value = "left"  },
            new() { Text = "Right", Value = "right"  }
        };

        MethodHelper.VerifySelectionItems(
            typeof(QuoteBlock),
            nameof(QuoteBlock.StyleOrientation),
            typeof(OrientationSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
}