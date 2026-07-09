using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class LocationPageTests : BaseTest
{
    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(LocationPage),
            nameof(LocationPage.SearchEngineVisibility),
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
        var locationPage = new LocationPage();
        
        locationPage.SetDefaultValues(_pageType);

        // Assert
        locationPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var locationPage = new LocationPage();
        
        locationPage.SetDefaultValues(_pageType);

        locationPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
         var locationPage = new LocationPage();
        
        locationPage.SetDefaultValues(_pageType);

        locationPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
         var locationPage = new LocationPage();
        
        locationPage.SetDefaultValues(_pageType);

        locationPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
         var locationPage = new LocationPage();
        
        locationPage.SetDefaultValues(_pageType);

        locationPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
         var locationPage = new LocationPage();
        
        locationPage.SetDefaultValues(_pageType);

        locationPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
         var locationPage = new LocationPage();
        
        locationPage.SetDefaultValues(_pageType);

        locationPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}