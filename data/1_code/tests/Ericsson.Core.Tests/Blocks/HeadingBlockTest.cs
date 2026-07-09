using EPiServer.Find.Helpers;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.GoalSelector;
using Ericsson.Core.Models.Properties.HeadingSize;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class HeadingBlockTests : BaseTest
{
    [Test]
    public void ShowInToCField_ShouldNotBeCheckedByDefault()
    {
        var headingBlock = new HeadingBlock();
        headingBlock.SetDefaultValues(null);

        headingBlock.ShowInToC.Should().BeFalse();
    }
    
    [Test]
    public void HeadingSizeField_ShouldHaveCorrectDefaultValue()
    {
        var headingBlock = new HeadingBlock();
        headingBlock.SetDefaultValues(null);

        headingBlock.HeadingSize.Should().Be(Global.HeadingSize.H3);
    }
    
    [Test]
    public void HeadingSizeField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = new List<SelectItem>
        {
            new() {Value = Global.HeadingSize.H2, Text = "H2"},
            new() {Value = Global.HeadingSize.H3, Text = "H3"},
            new() {Value = Global.HeadingSize.H4, Text = "H4"}
        };
        var headingBlock = new HeadingBlock();
        
        // Assert selection items
        MethodHelper.VerifySelectionItems(
            typeof(HeadingBlock),
            nameof(headingBlock.HeadingSize),
            typeof(HeadingSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
}