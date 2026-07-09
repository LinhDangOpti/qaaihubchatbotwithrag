using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class MarketingLandingPageTests : BaseTest
{
    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(MarketingLandingPage),
            nameof(MarketingLandingPage.SearchEngineVisibility),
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
        var marketingLandingPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketingLandingPage>();

        // Assert
        marketingLandingPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.NoindexNofollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var marketingLandingPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketingLandingPage>();

        marketingLandingPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
         var marketingLandingPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketingLandingPage>();

        marketingLandingPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
         var marketingLandingPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketingLandingPage>();

        marketingLandingPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
         var marketingLandingPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketingLandingPage>();

        marketingLandingPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
         var marketingLandingPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketingLandingPage>();

        marketingLandingPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
         var marketingLandingPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketingLandingPage>();

        marketingLandingPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}