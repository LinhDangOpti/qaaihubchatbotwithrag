using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.ChartHeightSelector;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class BubbleChartBlockTests : BaseTest
{
    [Test]
    public void XStartFromZeroField_ShouldBeCheckedByDefault()
    {
        var bubbleChartBlock = new BubbleChartBlock();
        bubbleChartBlock.SetDefaultValues(null);

        bubbleChartBlock.IsXStartFromZero.Should().BeTrue();
    }

    [Test]
    public void YStartFromZeroField_ShouldBeCheckedByDefault()
    {
        var bubbleChartBlock = new BubbleChartBlock();
        bubbleChartBlock.SetDefaultValues(null);

        bubbleChartBlock.IsYStartFromZero.Should().BeTrue();
    }

    [Test]
    public void HideTooltipField_ShouldNotCheckedByDefault()
    {
        var bubbleChartBlock = new BubbleChartBlock();
        bubbleChartBlock.SetDefaultValues(null);

        bubbleChartBlock.DisableTooltip.Should().BeFalse();
    }

    [Test]
    public void HeightField_ShouldHaveCorrectSelections()
    {
        var expectedItems = new List<SelectItem>
        {
            new() { Value = "", Text = "Small height" },
            new() { Value = "size-medium", Text = "Medium height" },
            new() { Value = "size-large", Text = "Large height" }
        };

        MethodHelper.VerifySelectionItems(
            typeof(BubbleChartBlock),
            nameof(BubbleChartBlock.Height),
            typeof(ChartHeightSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
}