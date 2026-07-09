using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class SmallHeroBlockTests : BaseTest
{
    [Test]
    public void UseHeroHeadingAsH1Field_ShouldBeCheckedByDefault()
    {
        var simpleHero = new SmallHeroBlock();
        simpleHero.SetDefaultValues(null);

        simpleHero.UseHeroH1.Should().BeFalse();
    }
}