using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class LatestNewsPageTests : BaseTest
{
    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(LatestNewsPage),
            nameof(LatestNewsPage.SearchEngineVisibility),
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
        var latestNewsPage = new LatestNewsPage();
        
        latestNewsPage.SetDefaultValues(_pageType);

        // Assert
        latestNewsPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var latestNewsPage = new LatestNewsPage();
        
        latestNewsPage.SetDefaultValues(_pageType);

        latestNewsPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
         var latestNewsPage = new LatestNewsPage();
        
        latestNewsPage.SetDefaultValues(_pageType);

        latestNewsPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
         var latestNewsPage = new LatestNewsPage();
        
        latestNewsPage.SetDefaultValues(_pageType);

        latestNewsPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
         var latestNewsPage = new LatestNewsPage();
        
        latestNewsPage.SetDefaultValues(_pageType);

        latestNewsPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
         var latestNewsPage = new LatestNewsPage();
        
        latestNewsPage.SetDefaultValues(_pageType);

        latestNewsPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
         var latestNewsPage = new LatestNewsPage();
        
        latestNewsPage.SetDefaultValues(_pageType);

        latestNewsPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}