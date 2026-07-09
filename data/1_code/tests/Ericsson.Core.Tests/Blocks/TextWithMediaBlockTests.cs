using System.ComponentModel.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories.Styles;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.MediaPlacement;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

/// <summary>
/// This block is actually two block types: TextWithYoutubeVideoBlock
/// and TextWithKalturaVideoBlock (although the first one is not
/// used anymore)
/// </summary>
public class TextWithMediaBlockTests : BaseTest
{
    [Test]
    public void MediaPlacementField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>
        {
            new() { Value = "top", Text = "Top" },
            new() { Value = "left", Text = "Left" },
            new() { Value = "right", Text = "Right" }
        };

        // Act
        var propertyInfo = typeof(TextWithKalturaVideoBlock).GetProperty(nameof(TextWithKalturaVideoBlock.VideoPlacement));
        propertyInfo.Should().NotBeNull();

        var uiHintAttribute =
            propertyInfo!.GetCustomAttributes(typeof(UIHintAttribute), false)
                .Cast<UIHintAttribute>()
                .FirstOrDefault();
        uiHintAttribute.Should().NotBeNull();

        // Arrange
        uiHintAttribute!.UIHint.Should().Be("MediaPlacement");

        var mediaPlacementEditorDescriptor = new MediaPlacement();
        mediaPlacementEditorDescriptor.ModifyMetadata(_extendedMetadata, new List<Attribute>());
        mediaPlacementEditorDescriptor.SelectionFactoryType.Should().Be(typeof(MediaPlacementSelectionFactory));

        var mediaPlacementSelectionFactory = new MediaPlacementSelectionFactory();

        // Assert
        var selectionItems = mediaPlacementSelectionFactory.GetSelections(_extendedMetadata).ToList();
        selectionItems.Should().BeEquivalentTo(expectedItems);
    }
    
    [Test]
    public void MediaPlacementField_ShouldHaveCorrectDefaultValue()
    {
        var textWithMediaBlock = new TextWithKalturaVideoBlock();
        textWithMediaBlock.SetDefaultValues(null);

        textWithMediaBlock.VideoPlacement.Should().Be("top");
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
            typeof(TextWithKalturaVideoBlock),
            nameof(TextWithKalturaVideoBlock.StyleAnimation),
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
            typeof(TextWithKalturaVideoBlock),
            nameof(TextWithKalturaVideoBlock.StyleOrientation),
            typeof(OrientationSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
}