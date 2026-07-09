using System.ComponentModel.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.BackgroundColor;
using Ericsson.Core.Models.Properties.MediaPlacement;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class TeaserEditorialBlockTests : BaseTest
{
    [Test]
    public void DisplayLinkAsButtonField_ShouldBeUncheckedByDefault()
    {
        var teaserEditorialBlock = new TeaserEditorialWithVideoBlock();
        teaserEditorialBlock.SetDefaultValues(null);

        teaserEditorialBlock.ShowTeaserAsButton.Should().BeFalse();
    }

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
        var propertyInfo = typeof(TeaserEditorialWithVideoBlock).GetProperty(nameof(TeaserEditorialWithVideoBlock.MediaPlacement));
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
        var teaserEditorialBlock = new TeaserEditorialWithVideoBlock();
        teaserEditorialBlock.SetDefaultValues(null);

        teaserEditorialBlock.MediaPlacement.Should().Be("top");
    }
}