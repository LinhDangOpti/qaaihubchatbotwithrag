using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class MarketplaceCompanyPageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        // Assert
        marketplaceCompanyPage.AppendBrowserTitleSuffix.Should().Be(false);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(CompanyPage),
            nameof(CompanyPage.SearchEngineVisibility),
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
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        // Assert
        marketplaceCompanyPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        marketplaceCompanyPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        marketplaceCompanyPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        marketplaceCompanyPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        marketplaceCompanyPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        marketplaceCompanyPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var marketplaceCompanyPage = new CompanyPage();
        marketplaceCompanyPage.SetDefaultValues(_pageType);

        marketplaceCompanyPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}