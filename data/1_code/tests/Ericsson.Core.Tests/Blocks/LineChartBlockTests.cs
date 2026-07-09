using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.ChartHeightSelector;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class LineChartBlockTests : BaseTest
{
    [Test]
    public void HideTooltipField_ShouldNotCheckedByDefault()
    {
        var lineChartBlock = new LineChartBlock();
        lineChartBlock.SetDefaultValues(null);

        lineChartBlock.DisableShowTooltip.Should().BeFalse();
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
            typeof(LineChartBlock),
            nameof(LineChartBlock.Height),
            typeof(ChartHeightSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
}