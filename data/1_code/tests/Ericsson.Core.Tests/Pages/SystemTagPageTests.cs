using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class SystemTagPageTests : BaseTest
{
    [Test]
    public void ExcludeFromExternalSitemapField_ShouldBeUncheckedByDefault()
    {
        var systemTagPage = new SystemTagPage();
        systemTagPage.SetDefaultValues(_pageType);
        
        systemTagPage.ExcludeFromSiteMap.Should().Be(false);
    }
    
    [Test]
    public void DisplayInNavigationField_ShouldBeUncheckedByDefault()
    {
        var systemTagPage = new SystemTagPage();
        systemTagPage.SetDefaultValues(_pageType);
        
        systemTagPage.VisibleInMenu.Should().Be(false);
    }
    
    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var systemTagPage = new SystemTagPage();
        systemTagPage.SetDefaultValues(_pageType);
        
        systemTagPage.IndexingDisabled.Should().Be(true);
    }
}