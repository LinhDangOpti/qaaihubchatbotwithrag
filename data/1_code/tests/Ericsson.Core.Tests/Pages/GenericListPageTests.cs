using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class GenericListPageTests : BaseTest
{
    [Test]
    public void DisplaySubscribeToFilteredResultLinkField_ShouldBeUncheckedByDefault()
    {
        var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        // Assert
        genericListPage.HideRssLink.Should().Be(false);
    }
    
    [Test]
    public void EnablePodcastRssField_ShouldBeUncheckedByDefault()
    {
        var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        // Assert
        genericListPage.EnablePodcastRss.Should().Be(false);
    }
    
    [Test]
    public void DisplayCategoryFilterField_ShouldBeCheckedByDefault()
    {
        var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        // Assert
        genericListPage.DisplayCategoryFilter.Should().Be(true);
    }
    
    [Test]
    public void DisplayPublishDateFilterField_ShouldBeCheckedByDefault()
    {
        var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        // Assert
        genericListPage.DisplayPublishDateFilter.Should().Be(true);
    }
    
    [Test]
    public void DisplayLocationFilterField_ShouldBeCheckedByDefault()
    {
        var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        // Assert
        genericListPage.DisplayLocationFilter.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(GenericListPage),
            nameof(GenericListPage.SearchEngineVisibility),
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
        var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        // Assert
        genericListPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        genericListPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
         var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        genericListPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
         var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        genericListPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
         var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        genericListPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
         var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        genericListPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
         var genericListPage = new GenericListPage();
        
        genericListPage.SetDefaultValues(_pageType);

        genericListPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}