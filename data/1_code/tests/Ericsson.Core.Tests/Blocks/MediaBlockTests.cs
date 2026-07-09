using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories.Styles;
using Ericsson.Core.Models.Blocks;
using FluentAssertions;
using Moq;

namespace Ericsson.Core.Tests.Blocks;

/// <summary>
/// Media Block is abstract class VideoBlock with inheritors
/// (KalturaVideoBlock and YoutubeVideoBlock)
/// </summary>
public class MediaBlockTests : BaseTest
{
    [Test]
    public void MediaIsAudioField_ShouldNotCheckedByDefault()
    {
        var mediaBlock = new Mock<VideoBlock>();
        mediaBlock.Object.SetDefaultValues(null);

        mediaBlock.Object.IsAudio.Should().BeFalse();
    }

    //KalturaVideoBlock
    [Test]
    public void FadeEffectField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>()
        {
            new() { Text = "--none--", Value = "" },
            new() { Text = "Fade in", Value = "strtl-animate"  }
        };

        MethodHelper.VerifySelectionItems(
            typeof(KalturaVideoBlock),
            nameof(KalturaVideoBlock.StyleAnimation),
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
            typeof(KalturaVideoBlock),
            nameof(KalturaVideoBlock.StyleOrientation),
            typeof(OrientationSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
}