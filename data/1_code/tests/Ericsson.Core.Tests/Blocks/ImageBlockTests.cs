using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class ImageBlockTests : BaseTest
{
    [Test]
    public void EnableLightBoxEffectField_ShouldBeUncheckedByDefault()
    {
        //Arrange
        var block = new ImageBlock();

        //Act
        block.SetDefaultValues(null);

        //Assert
        block.LightBoxEffectEnabled.Should().BeFalse();
    }
    
    [Test]
    public void ShowHotspotsField_ShouldBeUncheckedByDefault()
    {
        //Arrange
        var block = new ImageBlock();

        //Act
        block.SetDefaultValues(null);

        //Assert
        block.ShowHotspots.Should().BeFalse();
    }
}