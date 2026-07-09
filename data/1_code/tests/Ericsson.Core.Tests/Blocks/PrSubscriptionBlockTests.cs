using EPiServer.Core;
using Ericsson.Core.Models.Blocks;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class PrSubscriptionBlockTests : BaseTest
{
    [Test]
    public void CheckboxLabelField_ShouldHaveCorrectDefaultValue()
    {
        var expectedValue = new XhtmlString("I consent to my personal data being stored and processed for the purposes of receiving information and content from Ericsson. <br />" +
                                                "I agree that my data is processed in the manner described in Ericsson’s privacy policy and I understand that I can unsubscribe, and revoke my data, at any time.");
        var block = new PressReleaseSubscriptionFormBlock();
        block.SetDefaultValues(null);

        block.CheckboxLabel.Should().BeEquivalentTo(expectedValue);
    }
}