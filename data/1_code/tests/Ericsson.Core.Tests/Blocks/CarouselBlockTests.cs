using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.PropertyLists.CarouselTiles;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class CarouselBlockTests : BaseTest
{
    [Test]
    public void CarouselTile_BackgroundColorField_ShouldHaveCorrectSelections()
    {
        //Act
        var initialValue = new SelectItem { Value = Global.Theme.Blue, Text = "Blue" };
        var carouselBlock = new CarouselBlock
        {
            Tiles = new List<CarouselTile> { new() }
        };
        var firstTile = carouselBlock.Tiles.First();
        var expectedItems = new List<SelectItem>
        {
            initialValue,
            new() { Value = Global.Theme.Grey, Text = "Dark Gray" },
            new() { Value = Global.Theme.Purple, Text = "Purple" },
            new() { Value = Global.Theme.Yellow, Text = "Yellow" },
        };

        // Assert selection items
        MethodHelper.VerifySelectionItems(
            firstTile.GetType(),
            nameof(CarouselTile.Theme),
            typeof(CarouselTileThemeColorSelectionFactory),
            _extendedMetadata,
            expectedItems
        );

        // Assert initial value (must be asserted after)
        _extendedMetadata.InitialValue.Should()
            .BeEquivalentTo(initialValue);
    }
}