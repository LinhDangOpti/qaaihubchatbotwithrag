using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class MarketplaceProductPageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        // Assert
        marketplaceProductPage.AppendBrowserTitleSuffix.Should().Be(false);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(MarketplaceProductPage),
            nameof(MarketplaceProductPage.SearchEngineVisibility),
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
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        // Assert
        marketplaceProductPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        marketplaceProductPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        marketplaceProductPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        marketplaceProductPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        marketplaceProductPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        marketplaceProductPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var marketplaceProductPage = new MarketplaceProductPage();
        marketplaceProductPage.SetDefaultValues(_pageType);

        marketplaceProductPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}