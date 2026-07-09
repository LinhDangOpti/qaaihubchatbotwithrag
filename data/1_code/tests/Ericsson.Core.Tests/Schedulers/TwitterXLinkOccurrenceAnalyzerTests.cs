using FluentAssertions;
using Ericsson.Core.Schedulers.TwitterXLinkAuditJobs;

namespace Ericsson.Core.Tests.Schedulers;

public class TwitterXLinkOccurrenceAnalyzerTests
{
    private readonly TwitterXLinkOccurrenceAnalyzer _analyzer = new();

    [TestCase("twitter.com/xyz", "https://twitter.com/xyz", TwitterXLinkClassification.Case1)]
    [TestCase("twitter.com/xyz", "https://x.com/abc", TwitterXLinkClassification.Case2)]
    [TestCase("x.com/abc", "https://twitter.com/xyz", TwitterXLinkClassification.Case3)]
    [TestCase("Follow Ericsson", "https://twitter.com/xyz", TwitterXLinkClassification.Unclassified)]
    [TestCase("x.com/abc", "https://x.com/abc", TwitterXLinkClassification.NotApplicable)]
    public void Classify_Should_ReturnExpectedCase(string displayText, string hyperlinkUrl, TwitterXLinkClassification expected)
    {
        var result = _analyzer.Classify(displayText, hyperlinkUrl);

        result.Should().Be(expected);
    }

    [Test]
    public void Analyze_Should_ReturnOnlyMatchingTwitterOccurrences()
    {
        const string propertyValue = """
                                     <p>
                                         <a href="https://twitter.com/ericsson">twitter.com/ericsson</a>
                                         <a href="https://x.com/ericssonpress">twitter.com/ericssonpress</a>
                                         <a href="https://x.com/ericsson">x.com/ericsson</a>
                                     </p>
                                     """;

        var result = _analyzer.Analyze(propertyValue);

        result.Should().HaveCount(2);
        result.Select(item => item.Classification).Should().ContainInOrder(
            TwitterXLinkClassification.Case1,
            TwitterXLinkClassification.Case2);
    }

    [Test]
    public void Analyze_Should_HandleSchemeRelativeAndMixedCaseUrls()
    {
        const string propertyValue = """
                                     <div>
                                         <a href="//TWITTER.com/Ericsson">TWITTER.COM/Ericsson</a>
                                         <a href="HTTPS://twitter.com/Ericsson">x.com/Ericsson</a>
                                     </div>
                                     """;

        var result = _analyzer.Analyze(propertyValue);

        result.Should().HaveCount(2);
        result[0].Classification.Should().Be(TwitterXLinkClassification.Case1);
        result[1].Classification.Should().Be(TwitterXLinkClassification.Case3);
    }
}
