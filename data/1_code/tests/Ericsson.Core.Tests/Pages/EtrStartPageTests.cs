using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Properties.ETR;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class EtrStartPageTests : BaseTest
{
    [Test]
    public void ColorThemeField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = MethodHelper.GetColorThemeSelectItems();
        
        MethodHelper.VerifySelectionItems(
            typeof(EtrStartPage),
            nameof(EtrStartPage.Theme),
            typeof(EtrThemeSelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
    
    [Test]
    public void ColorThemeField_ShouldHaveCorrectDefaultValue()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);

        etrStartPage.Theme.Should().Be("blue");
    }
    
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);

        etrStartPage.AppendBrowserTitleSuffix.Should().Be(true);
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
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);
        
        etrStartPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }
    
    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);
        
        etrStartPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);

        etrStartPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);
        
        etrStartPage.IndexingDisabled.Should().Be(false);
    }
    
    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);
        
        etrStartPage.IncludeFeedbackToPage.Should().Be(false);
    }
    
    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);
        
        etrStartPage.EnableWebExperimentation.Should().Be(false);
    }
    
    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var etrStartPage = new EtrStartPage();
        etrStartPage.SetDefaultValues(_pageType);
        
        etrStartPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}