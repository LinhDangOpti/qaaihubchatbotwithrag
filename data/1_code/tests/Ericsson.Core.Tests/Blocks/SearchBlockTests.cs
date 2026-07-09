using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class SearchBlockTests : BaseTest
{
    [Test]
    public void IncludeSubFoldersField_ShouldHaveCorrectDefaultValue()
    {
        var searchBlock = new GenericSearchBlock();
        searchBlock.SetDefaultValues(null);

        searchBlock.IncludeSubfolder.Should().BeTrue();
    }
    
    [Test]
    public void UsePageNameAsSearchParamsField_ShouldHaveCorrectDefaultValue()
    {
        var searchBlock = new GenericSearchBlock();
        searchBlock.SetDefaultValues(null);

        searchBlock.UsingNameForSearch.Should().BeFalse();
    }
    
    [Test]
    public void NumberOfItemsField_ShouldHaveCorrectDefaultValue()
    {
        var searchBlock = new GenericSearchBlock();
        searchBlock.SetDefaultValues(null);

        searchBlock.NumberOfShowingItems.Should().Be(10);
    }
    
    [Test]
    public void PlaceholderTextField_ShouldHaveCorrectDefaultValue()
    {
        var searchBlock = new GenericSearchBlock();
        searchBlock.SetDefaultValues(null);

        searchBlock.SearchLabel.Should().Be("Search");
    }
}