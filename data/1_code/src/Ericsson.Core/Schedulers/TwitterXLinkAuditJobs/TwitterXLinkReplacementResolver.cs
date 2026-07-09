#nullable enable
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using EPiServer.ServiceLocation;

namespace Ericsson.Core.Schedulers.TwitterXLinkAuditJobs;

[ServiceConfiguration]
public sealed class TwitterXLinkReplacementResolver
{
    private static readonly Regex SocialUrlRegex = new(
        @"(?<![a-z0-9])(?:(?:https?:)?//)?(?:www\.)?(?<host>twitter\.com|x\.com)(?<path>/[^\s""'<>]*)?",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Dictionary<string, string> EricssonAccountMappings =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["ericssonpolska"] = "ericsson",
            ["ericssonpress"] = "ericsson",
            ["ericssonsustain"] = "ericsson",
        };

    public TwitterXLinkAnchorDecision Decide(string? displayText, string? hyperlinkUrl)
    {
        var hrefCandidate = ParseCandidate(hyperlinkUrl, TwitterXLinkValueSource.Href);
        var textCandidate = ParseCandidate(displayText, TwitterXLinkValueSource.Text);

        if (hrefCandidate?.Kind != TwitterXLinkKind.Twitter &&
            textCandidate?.Kind != TwitterXLinkKind.Twitter)
        {
            return TwitterXLinkAnchorDecision.NoChange();
        }

        var selectedCandidate = SelectCandidate(hrefCandidate, textCandidate);
        if (selectedCandidate == null)
        {
            return TwitterXLinkAnchorDecision.NoChange();
        }

        return new TwitterXLinkAnchorDecision
        {
            ShouldRewrite = true,
            TargetUrl = selectedCandidate.CanonicalUrl,
            Source = selectedCandidate.Source,
            RuleApplied = selectedCandidate.RuleApplied,
            HrefKind = hrefCandidate?.Kind ?? TwitterXLinkKind.None,
            TextKind = textCandidate?.Kind ?? TwitterXLinkKind.None,
        };
    }

    private static TwitterXLinkUrlCandidate? SelectCandidate(
        TwitterXLinkUrlCandidate? hrefCandidate,
        TwitterXLinkUrlCandidate? textCandidate)
    {
        return hrefCandidate?.Kind == TwitterXLinkKind.X
            ? hrefCandidate
            : textCandidate?.Kind == TwitterXLinkKind.X
                ? textCandidate
                : hrefCandidate?.Kind == TwitterXLinkKind.Twitter
                    ? hrefCandidate
                    : textCandidate?.Kind == TwitterXLinkKind.Twitter
                        ? textCandidate
                        : null;
    }

    private static TwitterXLinkUrlCandidate? ParseCandidate(string? rawValue, TwitterXLinkValueSource source)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return null;
        }

        var decodedValue = WebUtility.HtmlDecode(rawValue).Trim();
        var match = SocialUrlRegex.Match(decodedValue);
        if (!match.Success)
        {
            return null;
        }

        var host = match.Groups["host"].Value;
        var rawPath = NormalizePath(match.Groups["path"].Value);
        var kind = host.Equals("twitter.com", StringComparison.OrdinalIgnoreCase)
            ? TwitterXLinkKind.Twitter
            : TwitterXLinkKind.X;

        if (TryResolveEricssonMapping(rawPath, out var mappedUrl))
        {
            return new TwitterXLinkUrlCandidate
            {
                CanonicalUrl = mappedUrl,
                Kind = kind,
                RuleApplied = "Mapped account to https://x.com/ericsson",
                Source = source,
            };
        }

        return new TwitterXLinkUrlCandidate
        {
            CanonicalUrl = BuildCanonicalUrl(rawPath),
            Kind = kind,
            RuleApplied = kind == TwitterXLinkKind.Twitter
                ? "Converted twitter.com to https://x.com and removed www"
                : "Normalized x.com to https://x.com",
            Source = source,
        };
    }

    private static bool TryResolveEricssonMapping(string rawPath, out string mappedUrl)
    {
        mappedUrl = string.Empty;
        if (string.IsNullOrWhiteSpace(rawPath))
        {
            return false;
        }

        var pathWithoutFragment = rawPath.Split('#')[0];
        var pathWithoutQuery = pathWithoutFragment.Split('?')[0];
        var normalizedPath = pathWithoutQuery.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(normalizedPath))
        {
            return false;
        }

        var segments = normalizedPath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length != 1)
        {
            return false;
        }

        if (!EricssonAccountMappings.TryGetValue(segments[0], out var mappedAccount))
        {
            return false;
        }

        mappedUrl = $"https://x.com/{mappedAccount}";
        return true;
    }

    private static string BuildCanonicalUrl(string rawPath)
    {
        var normalizedPath = rawPath.Trim();
        if (string.IsNullOrWhiteSpace(normalizedPath))
        {
            return "https://x.com";
        }

        if (!normalizedPath.StartsWith('/'))
        {
            normalizedPath = "/" + normalizedPath;
        }

        normalizedPath = TrimTrailingSlashPreserveQuery(normalizedPath);
        return $"https://x.com{normalizedPath}";
    }

    private static string NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        var normalizedPath = WebUtility.HtmlDecode(path).Trim();
        normalizedPath = normalizedPath.TrimEnd('.', ',', ';', ':', ')');
        while (normalizedPath.StartsWith("//", StringComparison.Ordinal))
        {
            normalizedPath = normalizedPath[1..];
        }

        return normalizedPath;
    }

    private static string TrimTrailingSlashPreserveQuery(string path)
    {
        var fragmentIndex = path.IndexOf('#');
        var fragment = fragmentIndex >= 0 ? path[fragmentIndex..] : string.Empty;
        var pathAndQuery = fragmentIndex >= 0 ? path[..fragmentIndex] : path;

        var queryIndex = pathAndQuery.IndexOf('?');
        var query = queryIndex >= 0 ? pathAndQuery[queryIndex..] : string.Empty;
        var pathOnly = queryIndex >= 0 ? pathAndQuery[..queryIndex] : pathAndQuery;
        pathOnly = pathOnly.Length > 1 ? pathOnly.TrimEnd('/') : pathOnly;

        return $"{pathOnly}{query}{fragment}";
    }
}

public sealed class TwitterXLinkAnchorDecision
{
    public bool ShouldRewrite { get; init; }

    public string TargetUrl { get; init; } = string.Empty;

    public TwitterXLinkValueSource Source { get; init; }

    public string RuleApplied { get; init; } = string.Empty;

    public TwitterXLinkKind HrefKind { get; init; }

    public TwitterXLinkKind TextKind { get; init; }

    public static TwitterXLinkAnchorDecision NoChange()
    {
        return new TwitterXLinkAnchorDecision();
    }
}

internal sealed class TwitterXLinkUrlCandidate
{
    public string CanonicalUrl { get; init; } = string.Empty;

    public TwitterXLinkKind Kind { get; init; }

    public string RuleApplied { get; init; } = string.Empty;

    public TwitterXLinkValueSource Source { get; init; }
}

public enum TwitterXLinkValueSource
{
    None = 0,
    Href = 1,
    Text = 2,
}
