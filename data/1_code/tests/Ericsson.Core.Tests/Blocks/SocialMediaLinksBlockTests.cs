using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class SocialMediaLinksBlockTests : BaseTest
{
    [Test]
    public void HideIconTextField_ShouldHaveCorrectCheckboxItems()
    {
        var socialMediaLinksBlock = new SocialMediaLinksBlock();
        socialMediaLinksBlock.SetDefaultValues(null);

        socialMediaLinksBlock.HideLogoText.Should().BeFalse();
    }
}