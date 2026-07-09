using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class ChannelPartnerListPageTests : BaseTest
{
    [Test]
    public void AddEricssonAtTheEndOfBrowserTitleField_ShouldBeCheckedByDefault()
    {
        var eventPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        // Assert
        eventPage.AppendBrowserTitleSuffix.Should().Be(true);
    }

    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectSelections()
    {
        var expectedItems = MethodHelper.GetSearchEngineVisibilitySelectItems();

        MethodHelper.VerifySelectionItems(
            typeof(ChannelPartnerListPage),
            nameof(ChannelPartnerListPage.SearchEngineVisibility),
            typeof(SearchEngineVisibilitySelectionFactory),
            _extendedMetadata,
            expectedItems
        );
    }
    
    [Test]
    public void SearchEngineVisibilityField_ShouldHaveCorrectDefaultValue()
    {
        var channelPartnerListPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        channelPartnerListPage.SearchEngineVisibility.Should().Be(Global.RobotConfiguration.NoindexNofollow);
    }

    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var channelPartnerListPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        channelPartnerListPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void IsPrioritizedLandingPageField_ShouldBeUncheckedByDefault()
    {
        var channelPartnerListPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        channelPartnerListPage.IsPrioritizedLandingPage.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var channelPartnerListPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        channelPartnerListPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var channelPartnerListPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        channelPartnerListPage.IncludeFeedbackToPage.Should().Be(false);
    }

    [Test]
    public void EnableWebExperimentationField_ShouldBeUncheckedByDefault()
    {
        var channelPartnerListPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        channelPartnerListPage.EnableWebExperimentation.Should().Be(false);
    }

    [Test]
    public void PreventWordCloudJobRegenerateWordCloudField_ShouldBeUncheckedByDefault()
    {
        var channelPartnerListPage = MethodHelper.CreatePageInstanceWithMockedProperty<ChannelPartnerListPage>();

        channelPartnerListPage.PreventJobRegenerateWordCloud.Should().Be(false);
    }
}