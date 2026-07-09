using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class BlogPostPageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.AppendBrowserTitleSuffix.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(BlogPostPage),
            nameof(BlogPostPage.SearchEngineVisibility),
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
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }
    
    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void ShowLeftMenuField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.ShowLeftMenu.Should().Be(false);
    }

    [Test]
    public void ShowLeftMenuWithThisPageAsParentField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.ShowLeftMenuOnlyOneParentPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var blogPostPage = new BlogPostPage();
        blogPostPage.SetDefaultValues(_pageType);

        blogPostPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}