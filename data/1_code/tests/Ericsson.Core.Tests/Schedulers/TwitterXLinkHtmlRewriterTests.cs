using FluentAssertions;
using Ericsson.Core.Schedulers.TwitterXLinkAuditJobs;

namespace Ericsson.Core.Tests.Schedulers;

public class TwitterXLinkHtmlRewriterTests
{
    private readonly TwitterXLinkReplacementResolver _resolver = new();

    [TestCase("http://www.twitter.com/ericssonpress", "https://x.com/ericsson")]
    [TestCase("https://twitter.com/ericssonsustain", "https://x.com/ericsson")]
    [TestCase("http://www.twitter.com/uscellular", "https://x.com/uscellular")]
    [TestCase("https://wsf.hosting.augure.com/Augure_WSF/www.twitter.com/ericssonfran", "https://x.com/ericssonfran")]
    public void Decide_Should_ResolveExpectedTargetUrl(string input, string expected)
    {
        var decision = _resolver.Decide(input, input);

        decision.ShouldRewrite.Should().BeTrue();
        decision.TargetUrl.Should().Be(expected);
    }

    [Test]
    public void Decide_Should_PreferExistingXHrefOverTwitterText()
    {
        var decision = _resolver.Decide("twitter.com/legacyhandle", "https://x.com/OfficialCelcom");

        decision.ShouldRewrite.Should().BeTrue();
        decision.TargetUrl.Should().Be("https://x.com/OfficialCelcom");
        decision.Source.Should().Be(TwitterXLinkValueSource.Href);
    }

    [Test]
    public void Decide_Should_PreferExistingXTextOverTwitterHref()
    {
        var decision = _resolver.Decide("https://x.com/OfficialCelcom", "http://www.twitter.com/STEricssonForumm");

        decision.ShouldRewrite.Should().BeTrue();
        decision.TargetUrl.Should().Be("https://x.com/OfficialCelcom");
        decision.Source.Should().Be(TwitterXLinkValueSource.Text);
    }

    [Test]
    public void Rewrite_Should_UpdateBothHrefAndText_ToCanonicalUrl()
    {
        var rewriter = new TwitterXLinkHtmlRewriter(_resolver);
        const string html = """
                            <p><a href="http://www.twitter.com/ericssonpress">twitter.com/ericssonpress</a></p>
                            """;

        var result = rewriter.Rewrite(html);

        result.HasChanges.Should().BeTrue();
        result.Occurrences.Should().ContainSingle();
        result.Occurrences[0].UpdatedHyperlinkUrl.Should().Be("https://x.com/ericsson");
        result.Occurrences[0].UpdatedDisplayText.Should().Be("https://x.com/ericsson");
        result.UpdatedHtml.Should().Contain("href=\"https://x.com/ericsson\"");
        result.UpdatedHtml.Should().Contain(">https://x.com/ericsson</a>");
    }

    [Test]
    public void Rewrite_Should_PreserveDisplayText_WhenDisplayTextIsNotTwitterUrl()
    {
        var rewriter = new TwitterXLinkHtmlRewriter(_resolver);
        const string displayText = "we physically pasted a \"12\" on a sign of our named 5G commercial customers:";
        const string html = """
                            <p><a href="https://twitter.com/EricssonNetwork/status/1100066914888572929?ref_src=twsrc%5Etfw%7Ctwcamp%5Etweetembed%7Ctwterm%5E1100066914888572929&amp;ref_url=https%3A%2F%2Fwww.ericsson.com%2Fen%2Fblog%2F2019%2F2%2Fmwc-barcelona-2019-day-one">we physically pasted a "12" on a sign of our named 5G commercial customers:</a></p>
                            """;

        var result = rewriter.Rewrite(html);

        result.HasChanges.Should().BeTrue();
        result.Occurrences.Should().ContainSingle();
        result.Occurrences[0].UpdatedDisplayText.Should().Be(displayText);
        result.Occurrences[0].UpdatedHyperlinkUrl.Should().StartWith("https://x.com/EricssonNetwork/status/1100066914888572929");
        result.UpdatedHtml.Should().Contain("href=\"https://x.com/EricssonNetwork/status/1100066914888572929?");
        result.UpdatedHtml.Should().Contain($">{displayText}</a>");
        result.UpdatedHtml.Should().NotContain(">https://x.com/EricssonNetwork/status/1100066914888572929");
    }

    [Test]
    public void Rewrite_Should_NotProcessTwitterTweetBlockquote()
    {
        var rewriter = new TwitterXLinkHtmlRewriter(_resolver);
        const string html = """
                            <blockquote class="twitter-tweet"><p>Original tweet <a href="https://twitter.com/Ericsson/status/123">twitter.com/Ericsson/status/123</a></p></blockquote>
                            """;

        var result = rewriter.Rewrite(html);

        result.HasChanges.Should().BeFalse();
        result.UpdatedHtml.Should().Be(html);
        result.Occurrences.Should().BeEmpty();
    }

    [Test]
    public void Rewrite_Should_PreserveTwitterTweetBlockquote_WhenOtherAnchorsAreUpdated()
    {
        var rewriter = new TwitterXLinkHtmlRewriter(_resolver);
        const string tweetBlockquote =
            """<blockquote class="twitter-tweet"><p>Original tweet <a href="https://twitter.com/Ericsson/status/123">twitter.com/Ericsson/status/123</a></p></blockquote>""";
        const string html = $"""
                             <p><a href="https://twitter.com/ericssonpress">twitter.com/ericssonpress</a></p>
                             {tweetBlockquote}
                             """;

        var result = rewriter.Rewrite(html);

        result.HasChanges.Should().BeTrue();
        result.Occurrences.Should().ContainSingle();
        result.UpdatedHtml.Should().Contain("href=\"https://x.com/ericsson\"");
        result.UpdatedHtml.Should().Contain(tweetBlockquote);
    }

    [Test]
    public void Rewrite_Should_UseCanonicalXValueFromText_WhenHrefStillUsesTwitter()
    {
        var rewriter = new TwitterXLinkHtmlRewriter(_resolver);
        const string html = """
                            <p><a href="http://www.twitter.com/STEricssonForumm">https://x.com/OfficialCelcom</a></p>
                            """;

        var result = rewriter.Rewrite(html);

        result.HasChanges.Should().BeTrue();
        result.Occurrences.Should().ContainSingle();
        result.Occurrences[0].UpdatedHyperlinkUrl.Should().Be("https://x.com/OfficialCelcom");
        result.Occurrences[0].ResolvedFrom.Should().Be(TwitterXLinkValueSource.Text);
    }
}
