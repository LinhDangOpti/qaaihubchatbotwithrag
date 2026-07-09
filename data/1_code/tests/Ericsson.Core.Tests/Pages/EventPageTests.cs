using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class EventPageTests : BaseTest
{
    [Test]
    public void DigitalEventField_ShouldBeUncheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        // Assert
        eventPage.IsWebinar.Should().Be(false);
    }

    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        // Assert
        eventPage.AppendBrowserTitleSuffix.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var initialValue = new SelectItem
            { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow };
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(EventPage),
            nameof(EventPage.SearchEngineVisibility),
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
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        // Assert
        eventPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.IndexFollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        eventPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        eventPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        eventPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        eventPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        eventPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<EventPage>();

        eventPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}