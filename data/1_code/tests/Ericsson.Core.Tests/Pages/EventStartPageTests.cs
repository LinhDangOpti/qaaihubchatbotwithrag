using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class EventStartPageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        // Assert
        eventStartPage.AppendBrowserTitleSuffix.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(EventMainPage),
            nameof(EventMainPage.SearchEngineVisibility),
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
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        // Assert
        eventStartPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        eventStartPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        eventStartPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        eventStartPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        eventStartPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        eventStartPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var eventStartPage = new EventMainPage();
        eventStartPage.SetDefaultValues(_pageType);

        eventStartPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}