using EPiServer.Core;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Validations;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.ChartHeightSelector;
using Ericsson.Core.Models.Properties.ChartScaleTypeSelector;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class AreaChartBlockTests : BaseTest
{
    [Test]
    public void HideTooltipField_ShouldNotCheckedByDefault()
    {
        var areaChartBlock = new AreaChartBlock();
        areaChartBlock.SetDefaultValues(null);

        areaChartBlock.DisableShowTooltip.Should().BeFalse();
    }

    [Test]
    public void DisplayAsPercentageField_ShouldNotCheckedByDefault()
    {
        var areaChartBlock = new AreaChartBlock();
        areaChartBlock.SetDefaultValues(null);

        areaChartBlock.IsPercentageY.Should().BeFalse();
    }

    [Test]
    public void DisplayXAxisWithField_ShouldHaveCorrectSelections()
    {
        var expectedItems = new List<SelectItem>
        {
            new() { Value = "time", Text = "Timeline" },
            new() { Value = "point", Text = "Text" },
        };

        MethodHelper.VerifySelectionItems(
            typeof(AreaChartBlock),
            nameof(AreaChartBlock.ScaleType),
            typeof(ChartScaleTypeSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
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
            typeof(AreaChartBlock),
            nameof(AreaChartBlock.Height),
            typeof(ChartHeightSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
    
    [TestCase(null)]
    [TestCase("")]
    public void InputChartParameter_IsNullOrEmpty_ReturnsError(string inputChartParameters)
    {
        //Arrange
        const string errorMessage = "Input chart parameters is required";
        var block = new AreaChartBlock
        {
            Description = new XhtmlString("Test"),
            UnitX = "X",
            UnitY = "Y",
            InputChartParameters = new XhtmlString(inputChartParameters)
        };
        
        var validator = new AreaChartBlockValidation();
        
        //Act
        var validationErrors = validator.Validate(block).ToList();
        
        //Assert
        validationErrors.Count.Should().Be(1);
        validationErrors[0].ErrorMessage.Should().Be(errorMessage);
    }

    [Test]
    public void InputChartParameter_IsNotEmpty_ReturnEmptyError()
    {
        //Arrange
        var block = new AreaChartBlock
        {
            Description = new XhtmlString("test"),
            InputChartParameters = new XhtmlString("Sample chart data"),
            UnitX = "X",
            UnitY = "Y"
        };
        
        var validator = new AreaChartBlockValidation();
        
        //Act
        var validationErrors = validator.Validate(block).ToList();

        // Assert
        validationErrors.Count.Should().Be(0);
    }
}