#nullable enable
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using EPiServer.ServiceLocation;
using HtmlAgilityPack;

namespace Ericsson.Core.Schedulers.TwitterXLinkAuditJobs;

[ServiceConfiguration]
public sealed class TwitterXLinkHtmlRewriter
{
    private static readonly Regex WhiteSpaceRegex = new(@"\s+", RegexOptions.Compiled);
    private const string RewritableAnchorXPath =
        "//a[@href and not(ancestor::blockquote[contains(concat(' ', normalize-space(@class), ' '), ' twitter-tweet ')])]";

    private readonly TwitterXLinkReplacementResolver _replacementResolver;

    public TwitterXLinkHtmlRewriter(TwitterXLinkReplacementResolver replacementResolver)
    {
        _replacementResolver = replacementResolver;
    }

    public TwitterXLinkHtmlRewriteResult Rewrite(string? propertyValue)
    {
        if (string.IsNullOrWhiteSpace(propertyValue) ||
            !propertyValue.Contains("<a", StringComparison.OrdinalIgnoreCase) ||
            !propertyValue.Contains("twitter.com", StringComparison.OrdinalIgnoreCase))
        {
            return TwitterXLinkHtmlRewriteResult.NoChange(propertyValue ?? string.Empty);
        }

        var document = new HtmlDocument();
        document.LoadHtml(propertyValue);

        var anchors = document.DocumentNode.SelectNodes(RewritableAnchorXPath);
        if (anchors == null || anchors.Count == 0)
        {
            return TwitterXLinkHtmlRewriteResult.NoChange(propertyValue);
        }

        var occurrences = new List<TwitterXLinkReplacementOccurrence>();
        var changedCount = 0;

        foreach (var anchor in anchors)
        {
            var originalText = Normalize(anchor.InnerText);
            var originalHref = Normalize(anchor.GetAttributeValue("href", string.Empty));
            var decision = _replacementResolver.Decide(originalText, originalHref);
            if (!decision.ShouldRewrite)
            {
                continue;
            }

            var shouldUpdateHref = !originalHref.Equals(decision.TargetUrl, StringComparison.OrdinalIgnoreCase);
            var shouldUpdateDisplayText = ShouldRewriteDisplayText(originalText, decision) &&
                !originalText.Equals(decision.TargetUrl, StringComparison.OrdinalIgnoreCase);

            if (!shouldUpdateHref && !shouldUpdateDisplayText)
            {
                continue;
            }

            changedCount++;
            var originalAnchorHtml = anchor.OuterHtml;

            if (shouldUpdateHref)
            {
                anchor.SetAttributeValue("href", decision.TargetUrl);
            }

            if (shouldUpdateDisplayText)
            {
                // Preserve any trailing HTML content (like <br> tags) when updating display text
                var trailingHtml = ExtractTrailingHtml(anchor.InnerHtml, originalText);
                anchor.InnerHtml = HtmlEntity.Entitize(decision.TargetUrl) + trailingHtml;
            }

            occurrences.Add(new TwitterXLinkReplacementOccurrence
            {
                OccurrenceIndex = changedCount,
                OriginalDisplayText = originalText,
                OriginalHyperlinkUrl = originalHref,
                UpdatedDisplayText = shouldUpdateDisplayText ? decision.TargetUrl : originalText,
                UpdatedHyperlinkUrl = decision.TargetUrl,
                OriginalAnchorHtml = originalAnchorHtml,
                UpdatedAnchorHtml = anchor.OuterHtml,
                RuleApplied = decision.RuleApplied,
                ResolvedFrom = decision.Source,
            });
        }

        if (changedCount == 0)
        {
            return TwitterXLinkHtmlRewriteResult.NoChange(propertyValue);
        }

        return new TwitterXLinkHtmlRewriteResult
        {
            HasChanges = true,
            UpdatedHtml = document.DocumentNode.OuterHtml,
            Occurrences = occurrences,
        };
    }

    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var decodedValue = WebUtility.HtmlDecode(value);
        return WhiteSpaceRegex.Replace(decodedValue, " ").Trim();
    }

    private static bool ShouldRewriteDisplayText(string originalText, TwitterXLinkAnchorDecision decision)
    {
        return decision.TextKind is TwitterXLinkKind.Twitter or TwitterXLinkKind.X &&
            !WhiteSpaceRegex.IsMatch(originalText);
    }

    /// <summary>
    /// Extracts any trailing HTML content (such as &lt;br&gt; tags) that comes after the original text.
    /// This preserves formatting elements that appear after the link text when replacing the display URL.
    /// </summary>
    /// <param name="originalInnerHtml">The original inner HTML of the anchor element</param>
    /// <param name="originalText">The normalized original text content</param>
    /// <returns>The trailing HTML content, or empty string if none found</returns>
    private static string ExtractTrailingHtml(string originalInnerHtml, string originalText)
    {
        if (string.IsNullOrEmpty(originalInnerHtml) || string.IsNullOrEmpty(originalText))
        {
            return string.Empty;
        }

        // Decode the inner HTML to work with actual content
        var decodedHtml = WebUtility.HtmlDecode(originalInnerHtml);
        
        // Find where the original text appears in the decoded HTML
        var textIndex = decodedHtml.IndexOf(originalText, StringComparison.Ordinal);
        if (textIndex < 0)
        {
            // Text not found in the original HTML, return entire HTML as trailing content
            // This handles edge cases where normalization significantly changed the text
            return originalInnerHtml;
        }

        // Extract everything after the original text
        var endIndex = textIndex + originalText.Length;
        var trailing = originalInnerHtml.Substring(endIndex);
        
        return trailing;
    }
}

public sealed class TwitterXLinkHtmlRewriteResult
{
    public bool HasChanges { get; init; }

    public string UpdatedHtml { get; init; } = string.Empty;

    public IReadOnlyList<TwitterXLinkReplacementOccurrence> Occurrences { get; init; } =
        Array.Empty<TwitterXLinkReplacementOccurrence>();

    public static TwitterXLinkHtmlRewriteResult NoChange(string currentHtml)
    {
        return new TwitterXLinkHtmlRewriteResult
        {
            HasChanges = false,
            UpdatedHtml = currentHtml,
        };
    }
}

public sealed class TwitterXLinkReplacementOccurrence
{
    public int OccurrenceIndex { get; init; }

    public string OriginalDisplayText { get; init; } = string.Empty;

    public string OriginalHyperlinkUrl { get; init; } = string.Empty;

    public string UpdatedDisplayText { get; init; } = string.Empty;

    public string UpdatedHyperlinkUrl { get; init; } = string.Empty;

    public string OriginalAnchorHtml { get; init; } = string.Empty;

    public string UpdatedAnchorHtml { get; init; } = string.Empty;

    public string RuleApplied { get; init; } = string.Empty;

    public TwitterXLinkValueSource ResolvedFrom { get; init; }
}
