using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class BigHeroBlockTests: BaseTest
{
    [Test]
    public void UseHeroHeadingAsH1Field_ShouldBeCheckedByDefault()
    {
        var bigHeroBlock = new BigHeroBlock();
        bigHeroBlock.SetDefaultValues(null);

        bigHeroBlock.UseHeroH1.Should().BeTrue();
    }
}