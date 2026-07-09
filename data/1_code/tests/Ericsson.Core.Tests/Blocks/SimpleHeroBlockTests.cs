using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class SimpleHeroBlockTests : BaseTest
{
    [Test]
    public void UseHeroHeadingAsH1Field_ShouldBeCheckedByDefault()
    {
        var simpleHero = new SimpleHeroBlock();
        simpleHero.SetDefaultValues(null);

        simpleHero.UseHeroH1.Should().BeTrue();
    }
    
    [Test]
    public void EnableQuickLinksField_ShouldBeCheckedByDefault()
    {
        var simpleHero = new SimpleHeroBlock();
        simpleHero.SetDefaultValues(null);

        simpleHero.EnableQuickLinks.Should().BeFalse();
    }
}