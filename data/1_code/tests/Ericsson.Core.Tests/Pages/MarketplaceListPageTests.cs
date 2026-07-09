using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class MarketplaceListPageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        // Assert
        marketplaceListPage.AppendBrowserTitleSuffix.Should().Be(false);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(MarketplaceGenericListPage),
            nameof(MarketplaceGenericListPage.SearchEngineVisibility),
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
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        // Assert
        marketplaceListPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        marketplaceListPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        marketplaceListPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        marketplaceListPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        marketplaceListPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        marketplaceListPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var marketplaceListPage = new MarketplaceGenericListPage();
        marketplaceListPage.SetDefaultValues(_pageType);

        marketplaceListPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}