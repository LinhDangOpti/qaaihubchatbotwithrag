using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class PopupBlockTests : BaseTest
{
    [Test]
    public void DisplayAlsoOnSubPagesField_ShouldBeUncheckedByDefault()
    {
        var block = new PopupBlock();
        block.SetDefaultValues(null);
        
        block.ShowOnSubPages.Should().BeFalse();
    }
}