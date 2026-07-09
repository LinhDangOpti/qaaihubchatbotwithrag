using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Properties.ETR;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class EtrArticlePageTests : BaseTest
{
    [Test]
    public void DisplayTocBasedOnSubHeadingField_ShouldBeUncheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);

        etrArticlePage.UseAnchorLink.Should().Be(false);
    }
    
    [Test]
    public void ColorThemeField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = MethodHelper.GetColorThemeSelectItems();
        
        MethodHelper.VerifySelectionItems(
            typeof(EtrReportPage),
            nameof(EtrReportPage.ThemeColor),
            typeof(EtrThemeSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
    
    [Test]
    public void ColorThemeField_ShouldHaveCorrectDefaultValue()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);

        etrArticlePage.ThemeColor.Should().Be("blue");
    }
    
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);

        etrArticlePage.AppendBrowserTitleSuffix.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(EtrReportPage),
            nameof(EtrReportPage.SearchEngineVisibility),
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
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);
        
        etrArticlePage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }
    
    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);
        
        etrArticlePage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);

        etrArticlePage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);
        
        etrArticlePage.IndexingDisabled.Should().Be(false);
    }
    
    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);
        
        etrArticlePage.IncludeFeedbackToPage.Should().Be(false);
    }
    
    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);
        
        etrArticlePage.EnableWebExperimentation.Should().Be(false);
    }
    
    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var etrArticlePage = new EtrReportPage();
        etrArticlePage.SetDefaultValues(_pageType);
        
        etrArticlePage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}