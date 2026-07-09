#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using EPiServer.ServiceLocation;
using HtmlAgilityPack;

namespace Ericsson.Core.Schedulers.TwitterXLinkAuditJobs;

[ServiceConfiguration]
public sealed class TwitterXLinkOccurrenceAnalyzer
{
    private static readonly Regex LinkHostRegex = new(
        @"(?<![a-z0-9-])(?:(?:https?:)?//)?(?:[a-z0-9-]+\.)*(?<host>twitter\.com|x\.com)(?:[/?#]|$)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex WhiteSpaceRegex = new(@"\s+", RegexOptions.Compiled);

    public IReadOnlyList<TwitterXLinkAnchorOccurrence> Analyze(string? propertyValue)
    {
        if (string.IsNullOrWhiteSpace(propertyValue) ||
            !propertyValue.Contains("twitter.com", StringComparison.OrdinalIgnoreCase) ||
            !propertyValue.Contains("<a", StringComparison.OrdinalIgnoreCase))
        {
            return Array.Empty<TwitterXLinkAnchorOccurrence>();
        }

        var document = new HtmlDocument();
        document.LoadHtml(propertyValue);

        var anchors = document.DocumentNode.SelectNodes("//a[@href]");
        if (anchors == null || anchors.Count == 0)
        {
            return Array.Empty<TwitterXLinkAnchorOccurrence>();
        }

        var occurrences = new List<TwitterXLinkAnchorOccurrence>();
        foreach (var anchor in anchors)
        {
            var displayText = Normalize(anchor.InnerText);
            var hyperlinkUrl = Normalize(anchor.GetAttributeValue("href", string.Empty));
            var classification = Classify(displayText, hyperlinkUrl);
            if (classification == TwitterXLinkClassification.NotApplicable)
            {
                continue;
            }

            occurrences.Add(new TwitterXLinkAnchorOccurrence
            {
                Classification = classification,
                DisplayText = displayText,
                HyperlinkUrl = hyperlinkUrl,
                AnchorHtml = anchor.OuterHtml,
            });
        }

        return occurrences;
    }

    public TwitterXLinkClassification Classify(string? displayText, string? hyperlinkUrl)
    {
        var textKind = GetLinkKind(displayText);
        var linkKind = GetLinkKind(hyperlinkUrl);
        if (textKind != TwitterXLinkKind.Twitter && linkKind != TwitterXLinkKind.Twitter)
        {
            return TwitterXLinkClassification.NotApplicable;
        }

        return (textKind, linkKind) switch
        {
            (TwitterXLinkKind.Twitter, TwitterXLinkKind.Twitter) => TwitterXLinkClassification.Case1,
            (TwitterXLinkKind.Twitter, TwitterXLinkKind.X) => TwitterXLinkClassification.Case2,
            (TwitterXLinkKind.X, TwitterXLinkKind.Twitter) => TwitterXLinkClassification.Case3,
            _ => TwitterXLinkClassification.Unclassified,
        };
    }

    private static TwitterXLinkKind GetLinkKind(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return TwitterXLinkKind.None;
        }

        var matches = LinkHostRegex.Matches(Normalize(value));
        if (matches.Count == 0)
        {
            return TwitterXLinkKind.None;
        }

        var distinctHosts = matches
            .Select(match => match.Groups["host"].Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (distinctHosts.Count > 1)
        {
            return TwitterXLinkKind.Mixed;
        }

        return distinctHosts[0].Equals("twitter.com", StringComparison.OrdinalIgnoreCase)
            ? TwitterXLinkKind.Twitter
            : TwitterXLinkKind.X;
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
}

public sealed class TwitterXLinkAnchorOccurrence
{
    public TwitterXLinkClassification Classification { get; init; }

    public string DisplayText { get; init; } = string.Empty;

    public string HyperlinkUrl { get; init; } = string.Empty;

    public string AnchorHtml { get; init; } = string.Empty;
}

public enum TwitterXLinkClassification
{
    NotApplicable = 0,
    Case1 = 1,
    Case2 = 2,
    Case3 = 3,
    Unclassified = 4,
}

public enum TwitterXLinkKind
{
    None = 0,
    Twitter = 1,
    X = 2,
    Mixed = 3,
}
