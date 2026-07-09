using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class ArticlePageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);

        articlePage.AppendBrowserTitleSuffix.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(ArticlePage),
            nameof(ArticlePage.SearchEngineVisibility),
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
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }
    
    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.ExcludeFromSiteMap.Should().Be(false);
    }
    
    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.IsPrioritizedLandingPage.Should().Be(false);
    }
    
    [Test]
    public void ShowLeftMenuField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.ShowLeftMenu.Should().Be(false);
    }
    
    [Test]
    public void ShowLeftMenuWithThisPageAsParentField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.ShowLeftMenuOnlyOneParentPage.Should().Be(false);
    }
    
    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.IndexingDisabled.Should().Be(false);
    }
    
    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.IncludeFeedbackToPage.Should().Be(false);
    }
    
    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.EnableWebExperimentation.Should().Be(false);
    }
    
    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var articlePage = new ArticlePage();
        articlePage.SetDefaultValues(_pageType);
        
        articlePage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}