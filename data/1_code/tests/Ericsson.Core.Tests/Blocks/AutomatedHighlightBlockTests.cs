using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.DisplayAutomated;

namespace Ericsson.Core.Tests.Blocks;

public class AutomatedHighlightBlockTests : BaseTest
{
    [Test]
    public void NumberOfItemsField_ShouldNotCheckedByDefault()
    {
        var expectedItems = new List<SelectItem>
        {
            new() { Value = Global.Columns.ThreeColumns, Text = "3x33%" },
            new() { Value = Global.Columns.TwoColumns, Text = "2x50%" }
        };

        MethodHelper.VerifySelectionItems(
            typeof(AutomatedHighlightBlock),
            nameof(AutomatedHighlightBlock.DisplayOption),
            typeof(DisplayAutomated),
            _extendedMetadata,
            expectedItems
        );
    }
}