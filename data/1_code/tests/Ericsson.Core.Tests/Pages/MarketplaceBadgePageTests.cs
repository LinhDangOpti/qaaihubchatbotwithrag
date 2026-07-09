using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Implementations;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class MarketplaceBadgePageTests : BaseTest
{
    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var badgeTagPage = new BadgeTagPage();

        badgeTagPage.SetDefaultValues(_pageType);

        badgeTagPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
        var badgeTagPage = new BadgeTagPage();

        badgeTagPage.SetDefaultValues(_pageType);

        badgeTagPage.IndexingDisabled.Should().Be(false);
    }

    [Test]
    public void IncludeFeedbackFeatureToPageField_ShouldBeUncheckedByDefault()
    {
        var badgeTagPage = new BadgeTagPage();

        badgeTagPage.SetDefaultValues(_pageType);

        badgeTagPage.IncludeFeedbackToPage.Should().Be(false);
    }
}