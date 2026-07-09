using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Pages;
using FluentAssertions;

namespace Ericsson.Core.Tests.Pages;

public class MarketTagPageTests : BaseTest
{
    [Test]
    public void ExcludeFromExternalSideMapField_ShouldBeUncheckedByDefault()
    {
        var marketTagPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketTagPage>();

        marketTagPage.ExcludeFromSiteMap.Should().Be(false);
    }

    [Test]
    public void DisableEpiFindIndexingField_ShouldBeUncheckedByDefault()
    {
         var marketTagPage = MethodHelper.CreatePageInstanceWithMockedProperty<MarketTagPage>();

        marketTagPage.IndexingDisabled.Should().Be(true);
    }
}