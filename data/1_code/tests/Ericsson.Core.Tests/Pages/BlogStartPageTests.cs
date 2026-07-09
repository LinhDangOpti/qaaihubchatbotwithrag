using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class BlogStartPageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);

        blogStartPage.AppendBrowserTitleSuffix.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(BlogStartPage),
            nameof(BlogStartPage.SearchEngineVisibility),
            typeof(SearchEngineVisibilitySelectionFactory),
            _extendedMetadata,
            expectedItems
        );
        
        // Assert initial value (must be asserted after)
        _extendedMetadata.InitialValue.Should()
            .BeEquivalentTo(initialValue);
    }
    
    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectDefaultValueIndexFollow()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);
        
        blogStartPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }
    
    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);
        
        blogStartPage.ExcludeFromSiteMap.Should().Be(false);
    }
    
    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);
        
        blogStartPage.IsPrioritizedLandingPage.Should().Be(false);
    }
    
    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);
        
        blogStartPage.IndexingDisabled.Should().Be(false);
    }
    
    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);
        
        blogStartPage.IncludeFeedbackToPage.Should().Be(false);
    }
    
    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);
        
        blogStartPage.EnableWebExperimentation.Should().Be(false);
    }
    
    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var blogStartPage = new BlogStartPage();
        blogStartPage.SetDefaultValues(_pageType);
        
        blogStartPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}