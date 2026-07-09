using EPiServer.Core.Html.StringParsing;
using EPiServer.Core;
using EPiServer;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Configuration;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using EPiBootstrapArea;
using System.Web;

namespace Ericsson.Core.Helpers;

public static class StringHelpers
{
    private static Random _random;
    private static object syncObj = new object();
    private static string _reservedCharacters = "!*'();:@&=+$,/?%#[]";

    private static string[] _fileExtensions =
    [
        // Document files
        "pdf", "doc", "docx", "xls", "xlsx", "ppt", "pptx", "txt", "rtf", "odt", "csv", "epub", "mobi",
        // Image files
        "jpg", "jpeg", "png", "gif", "bmp", "tiff", "svg", "ico", "webp", "psd", "ai", "eps",
        // Audio files
        "mp3", "wav", "aac", "flac", "m4a", "wma", "ogg", "aiff", "mid",
        // Video files
        "mp4", "avi", "mkv", "mov", "flv", "wmv", "mpeg", "webm", "3gp", "m4v",
        // Compressed and archive files
        "zip", "rar", "7z", "tar", "gz", "bz2", "xz", "iso", "dmg", "tgz",
        // Executable files
        "exe", "msi", "bat", "sh", "apk", "deb", "rpm", "bin",
        // Code and script files
        "css", "js", "json", "xml", "php", "java", "py", "rb", "go", "cpp", "c", "cs", "swift", "ts", "sql",
        // Database files
        "db", "sqlite", "accdb", "mdb", "sql", "dbf",
        // Font files
        "ttf", "otf", "woff", "woff2",
        // Disk image files
        "iso", "img", "bin", "vmdk", "vdi",
        // Backup and temp files
        "bak", "tmp", "log",
        // 3D model files
        "obj", "fbx", "stl", "dae", "3ds",
        // Email and calendar files
        "eml", "ics", "vcf",
        // Torrent files
        "torrent"
    ];
    
    private static GeneralConfiguration _generalConfiguration =
        ServiceLocator.Current.GetService<GeneralConfiguration>();

    private static UrlResolver UrlResolver => ServiceLocator.Current.GetInstance<UrlResolver>();
    
    private static IDisplayModeFallbackProvider DisplayModeFallbackProvider =>
        ServiceLocator.Current.GetInstance<IDisplayModeFallbackProvider>();

    /// <summary>
    /// Truncate given string to a length
    /// </summary>
    /// <remarks>Copy from EPiServer.Find.Helpers.Text.StringExtensions</remarks>
    public static string Truncate(this string value, int maxLength, bool endWithEllipsis = false)
    {
        if (value == null)
            return string.Empty;

        if (value.Length <= maxLength)
            return value;

        if (value.IndexOf(" ", StringComparison.InvariantCultureIgnoreCase) == -1)
            return !endWithEllipsis
                ? value.Substring(0, maxLength)
                : string.Concat(value.Substring(0, maxLength), Global.Ellipsis);

        int length1 = value.IndexOf(" ", maxLength, StringComparison.InvariantCultureIgnoreCase);

        if (length1 != -1)
            return !endWithEllipsis
                ? value.Substring(0, length1)
                : string.Concat(value.Substring(0, length1), Global.Ellipsis);

        int length2 = value.LastIndexOf(" ", StringComparison.InvariantCultureIgnoreCase);

        return !endWithEllipsis
            ? value.Substring(0, length2)
            : string.Concat(value.Substring(0, length2), Global.Ellipsis);
    }

    /// <summary>
    /// Gets the account part from a link to social media profile (normally this is the last segment of the url).
    /// If the input string is not an url, it will be returned.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns></returns>
    public static string GetAccountPart(this string value)
    {
        // Check if string is an url.
        var isUrl = Uri.TryCreate(value, UriKind.Absolute, out var uriResult);
        if (!isUrl)
            return value;

        var path = uriResult.GetLeftPart(UriPartial.Path);
        if (!string.IsNullOrEmpty(path))
        {
            // Account part is the last segment of the url.
            if (path.IndexOf("/", StringComparison.Ordinal) != -1)
            {
                return path.Split(new[] { "/" }, StringSplitOptions.RemoveEmptyEntries).Last();
            }
        }

        return path;
    }

    /// <summary>
    /// Gets the breadcrumb title from a public content page.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns></returns>
    public static string GetBreadcrumbTitle(PublicContentPage page)
    {
        var title = page.GetNavigationHeading();
        return title;
    }

    /// <summary>
    /// Trims the length of the breadcrumb title if it is greater than 33 characters.
    /// The trimmed string will have 30 first characters of input string, plus "..." at the end.
    /// </summary>
    /// <param name="input">The input string.</param>
    /// <returns></returns>
    public static string TrimBreadcrumbTitleLength(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        // Max length of Breadcrumb title is 33
        if (input.Length <= 33)
        {
            return input;
        }

        return $"{input.Substring(0, 30)}...";
    }

    /// <summary>
    /// Remove all html tags from a string. 
    /// </summary>
    /// <param name="html"></param>
    /// <returns></returns>
    public static string StripHTML(string html)
    {
        if (string.IsNullOrEmpty(html))
            return html;

        //Remove html tags
        html = Regex.Replace(html, @"<.*?>", string.Empty);

        //Remove special characters
        html = Regex.Replace(html, @"\t|\n|\r", string.Empty);

        //Remove multiple whitespace
        html = Regex.Replace(html, @"\s+", " ");

        //Remove space
        html = Regex.Replace(html, @"&nbsp;", " ");

        return html;
    }

    public static string StripHtmlWithHtmlDecode(string html)
    {
        if (string.IsNullOrEmpty(html))
        {
            return html;
        }
        html = HttpUtility.HtmlDecode(html);
        return StripHTML(html);
    }

    /// <summary>Gets the file extension from an url or a path.</summary>
    /// <param name="url">The URL.</param>
    /// <returns></returns>
    public static string GetFileExtension(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        
        var extension = Uri.TryCreate(url, UriKind.Absolute, out var uri)
            ? Path.GetExtension(uri.LocalPath).TrimStart('.')
            : Path.GetExtension(url).TrimStart('.');

        return _fileExtensions.Contains(extension) ? extension : null;
    }

    /// <summary>
    /// Remove HTTP, HTTPS, WWWW on url
    /// </summary>
    /// <param name="url"></param>
    /// <returns></returns>
    public static string StripUrl(string url)
    {
        if (!string.IsNullOrWhiteSpace(url))
        {
            return url.Replace("http://", "").Replace("https://", "").Replace("www.", "");
        }

        return null;
    }

    /// <summary>
    /// Validate string is email or not
    /// </summary>
    /// <param name="address"></param>
    /// <returns></returns>
    public static bool IsEmailValid(string address)
    {
        if (string.IsNullOrEmpty(address))
            return false;

        var regex = new Regex(Global.EmailRegexPattern, RegexOptions.Compiled);

        return regex.IsMatch(address);
    }

    /// <summary>
    /// Parses date time string to a nullable DateTime type according to specified format. Will return null if the string is null or not a valid datetime.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="format">The format.</param>
    /// <returns></returns>
    public static DateTime? ParseDateTime(string value, string format)
    {
        DateTime? fromDateParam = null;

        if (!string.IsNullOrWhiteSpace(value))
        {
            if (DateTime.TryParseExact(value,
                    format,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedDate))
                fromDateParam = parsedDate.Date;
        }

        return fromDateParam;
    }

    public static string SizeSuffix(long value, int decimalPlaces = 1)
    {
        string[] sizeSuffixes = { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };

        if (value < 0)
        {
            return "-" + SizeSuffix(-value);
        }

        int i = 0;
        decimal dValue = value;
        while (Math.Round(dValue, decimalPlaces) >= 1000)
        {
            dValue /= 1024;
            i++;
        }

        return string.Format("{0:n" + decimalPlaces + "} {1}", dValue, sizeSuffixes[i]);
    }

    /// <summary>
    /// Gets the actual edge cache tag header (prefix with environment name to ensure purging Akamai by cache tag only affect the current environment).
    /// </summary>
    /// <param name="edgeCacheTag">The edge cache tag.</param>
    /// <returns></returns>
    public static string GetActualEdgeCacheTagHeader(string edgeCacheTag)
    {
        return $"{_generalConfiguration.Environment}-{edgeCacheTag}";
    }

    /// <summary>
    /// Remove all special characters from string
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    [Obsolete("This method remove all Arabic characters, not sure about other unicode characters. Use with caution.")]
    public static string RemoveSpecialCharacters(this string str)
    {
        StringBuilder sb = new StringBuilder();

        foreach (char c in str)
        {
            if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }

    /// <summary>
    /// Remove all special characters from string so it can be used as an css id selector.
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static string ToHeadingId(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            return string.Empty;
        }

        StringBuilder sb = new StringBuilder();
        Regex letterRegex = new Regex(@"\p{L}");
        foreach (char c in str)
        {
            if ((c >= '0' && c <= '9') || c == '_' || letterRegex.IsMatch(c.ToString()))
            {
                sb.Append(c);
            }
        }

        return sb.ToString().ToLower();
    }

    public static string RandomString(int length)
    {
        lock (syncObj)
        {
            if (_random == null)
                _random = new Random();

            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[_random.Next(s.Length)]).ToArray());
        }
    }

    /// <summary>
    /// Transform a string to camel case. Not very effective in performance-wise, don't overuse this.
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static string ToCamelCase(this string str)
    {
        var dict = new Dictionary<string, int>
        {
            { str, 0 },
        };
        var serializedObject = JsonConvert.SerializeObject(dict, new JsonSerializerSettings
        {
            ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
        });
        var result = JsonConvert.DeserializeObject<Dictionary<string, int>>(serializedObject);
        return result.Keys.First();
    }

    public static string StripSpecialCharacters(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return string.Empty;

        var sb = new StringBuilder();

        foreach (char @char in str)
        {
            if (_reservedCharacters.IndexOf(@char) == -1)
                sb.Append(@char);
            else
                sb.AppendFormat("-");
        }

        return sb.ToString();
    }

    public static string ConvertUrlsToLinks(this string msg)
    {
        if (!string.IsNullOrWhiteSpace(msg))
        {
            var reg = new Regex(Global.UrlRegexPattern, RegexOptions.IgnoreCase);
            return
                reg.Replace(msg,
                        "<a href=\"$1\" title=\"Click to open in a new window or tab\" target=\"&#95;blank\">$1</a>")
                    .Replace("href=\"www", "href=\"http://www");
        }

        return msg;
    }

    public static string StripBrightEdgeResponse(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return null;

        str = Regex.Replace(str, @"\t|\n|\r", string.Empty);

        var leftBracket = str.IndexOf('{');

        //No valid json data returned
        if (leftBracket == -1)
            return string.Empty;

        var beginJson = str.Substring(0, leftBracket);

        str = str.Replace(beginJson, "");

        var rightBracket = str.LastIndexOf('}');

        var endJson = str.Substring(rightBracket + 1);

        str = str.Replace(endJson, "");

        return str;
    }

    /// <summary>
    /// Use fallback value when the original one is null or empty. This method does not return null. Eventually it will fallback to string.Empty.
    /// </summary>
    /// <param name="str"></param>
    /// <param name="fallbackText">Fallback value. Default to "".</param>
    /// <returns></returns>
    public static string Fallback(this string str, string fallbackText = null)
    {
        return (!string.IsNullOrEmpty(str) ? str : fallbackText) ?? string.Empty;
    }

    public static List<KeyValuePair<string, string>> ConvertQueryStringToProductFeatures(string queryString)
    {
        List<KeyValuePair<string, string>> productFeatures = null;

        if (!string.IsNullOrEmpty(queryString))
        {
            var parameters = queryString.Split('|');

            productFeatures = new List<KeyValuePair<string, string>>();

            foreach (var str in parameters)
            {
                var segments = str.Split('=');

                if (segments.Length == 2)
                {
                    //handle multiple value in feature
                    if (segments[1].Contains(","))
                    {
                        var valueList = segments[1].Split(',');

                        foreach (var item in valueList)
                        {
                            productFeatures.Add(new KeyValuePair<string, string>(segments[0], item));
                        }
                    }
                    else
                    {
                        productFeatures.Add(new KeyValuePair<string, string>(segments[0], segments[1]));
                    }
                }
            }
        }

        return productFeatures;
    }

    /// <summary>
    /// Convert the relative path to absolute url using current httpRequest.
    /// </summary>
    /// <param name="relativePath"></param>
    /// <param name="httpRequest"></param>
    /// <returns></returns>
    public static string ToAbsoluteUrl(this string relativePath, HttpRequest httpRequest)
    {
        if (httpRequest == null)
        {
            throw new ArgumentNullException("httpRequest",
                "Unable to generate absolute url because httpRequest is null");
        }

        if (relativePath == null)
        {
            return null;
        }

        return UriHelper.BuildAbsolute(httpRequest.Scheme, httpRequest.Host, httpRequest.PathBase, relativePath);
    }

    public static bool IsNotNullOrWhiteSpace(this string text)
    {
        return !string.IsNullOrWhiteSpace(text);
    }

    //TODO: implement Global.UrlRewriteProvider
    public static string ToExternalUrl(this string sourceUrl)
    {
        if (string.IsNullOrWhiteSpace(sourceUrl))
            return sourceUrl;

        // if email link
        if (sourceUrl.Contains("mailto:"))
        {
            return sourceUrl;
        }

        var url = new UrlBuilder(sourceUrl);

        //Global.UrlRewriteProvider.ConvertToExternal(url, null, Encoding.UTF8);
        var friendlyUrl = UriSupport.AbsoluteUrlBySettings(url.ToString());
        return friendlyUrl;
    }

    public static string ConvertFriendlyUrlInXhtmlString(this XhtmlString xhtmlString)
    {
        StringBuilder sBuilder = new StringBuilder();
        if (!(xhtmlString == null || xhtmlString.IsEmpty))
        {
            foreach (IStringFragment sFragment in xhtmlString.Fragments)
            {
                UrlFragment uFragment = sFragment as UrlFragment;
                if (uFragment != null)
                {
                    try
                    {
                        var externalUrl = uFragment.InternalFormat.ToExternalUrl();

                        var content = UrlResolver.Route(new UrlBuilder(externalUrl));

                        sBuilder.Append(content.GetFriendlyUrl().ToExternalUrl());

                        continue;
                    }
                    catch (Exception)
                    {
                    }
                }

                sBuilder.Append(sFragment.GetViewFormat());
            }
        }

        return sBuilder.ToString();
    }

    public static string GetSubStringWithFullWords(this string input, int length, out bool isTruncated )
    {
        isTruncated = false;
        // Check if input is null or empty
        if (string.IsNullOrEmpty(input) || length <= 0)
        {
            return string.Empty;
        }
        
        // If the length is longer than the input, return the entire string
        if (input.Length <= length)
        {
            return input;
        }

        isTruncated = true;
        
        var lastSpace = input.LastIndexOf(' ', length);

        return input.Substring(0, lastSpace == -1 ? length : lastSpace);
    }

    public static string GetWordsUpToLength(this XhtmlString input, int length, bool autoAdd3Dot = true)
    {
        if (input == null)
        {
            return string.Empty;
        }
        var text = StripHtmlWithHtmlDecode(input.ToString());
        var truncateWords = text.Truncate(length, autoAdd3Dot);
        return !string.IsNullOrEmpty(truncateWords) ? truncateWords : string.Empty;
    }

    
    public static string RemoveStyleAttributeFromStringHtml(this string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }
        string pattern = @"\s*style\s*=\s*""[^""]*""";
        return Regex.Replace(input, pattern, "", RegexOptions.IgnoreCase);
    }
    
    public static List<string> GetDisplayModeFriendlyNamesByTags(IEnumerable<string> tags)
    {
        var displayModes = DisplayModeFallbackProvider.GetAll();

        //Get friendly names for display options
        return (from displayOption in tags
            select displayModes.FirstOrDefault(m => m.Tag.Equals(displayOption, StringComparison.OrdinalIgnoreCase))
            into mode
            where mode != null
            select mode.Name).ToList();
    }
}