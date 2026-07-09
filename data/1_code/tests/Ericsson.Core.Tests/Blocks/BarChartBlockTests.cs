using EPiServer.Core;
using Ericsson.Core.Business.Validations;
using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class BarChartBlockTests: BaseTest
{
    [Test]
    public void ShowStackedBarField_ShouldNotCheckedByDefault()
    {
        var barChartBlock = new BarChartBlock();
        barChartBlock.SetDefaultValues(null);

        barChartBlock.IsStacked.Should().BeFalse();
    }

    [Test]
    public void HideTooltipField_ShouldNotCheckedByDefault()
    {
        var barChartBlock = new BarChartBlock();
        barChartBlock.SetDefaultValues(null);
        
        barChartBlock.DisableShowTooltip.Should().BeFalse();
    }
    
    [TestCase(null)]
    [TestCase("")]
    public void InputChartParameter_IsNullOrEmpty_ReturnError(string inputChartParameters)
    {
        //Arrange
        const string errorMessage = "Input chart parameters is required";
        var block = new BarChartBlock()
        {
            Description = new XhtmlString(inputChartParameters)
        };

        var validator = new BarChartBlockValidation();
        
        //Act
        var validationErrors = validator.Validate(block).ToList();
        
        //Assert
        validationErrors.Count.Should().Be(1);
        validationErrors[0].ErrorMessage.Should().Be(errorMessage);
    }
}