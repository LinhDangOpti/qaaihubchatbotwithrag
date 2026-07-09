using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel.Syndication;
using EPiServer.Web.Routing;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Services.Rss
{
    /// <summary>
    /// Injectable service that replaces the static NewsRssHelper.
    /// </summary>
    public class NewsRssService : INewsRssService
    {
        private readonly IUrlResolver _urlResolver;
        private readonly ContentLocator _contentLocator;

        public NewsRssService(IUrlResolver urlResolver, ContentLocator contentLocator)
        {
            _urlResolver = urlResolver;
            _contentLocator = contentLocator;
        }

        public SyndicationFeed CreateSyndicationFeed<T>(PublicContentPage currentPage, PagedResultModel<T> collection, Uri currentUrl, int page = 1) where T : PublicContentPage
        {
            var feed = new SyndicationFeed()
            {
                Id = currentUrl.ToString(),
                Title = SyndicationContent.CreatePlaintextContent(!string.IsNullOrWhiteSpace(currentPage.Heading) ? currentPage.Heading : currentPage.Name),
                Copyright = SyndicationContent.CreatePlaintextContent($"© {DateTime.Now.Year} - {WebApiConstants.BlogRssCopyRight}"),
                Language = currentPage.Language.Name,
            };

            var items = collection.Items.Select(t => ConvertContentForRss(t, currentUrl.GetLeftPart(UriPartial.Authority)));
            feed.Items = items;

            // Self link (Required) - The URL for the syndication feed.
            feed.Links.Add(SyndicationLink.CreateSelfLink(currentUrl, "application/rss+xml"));

            feed.Links.Add(SyndicationLink.CreateAlternateLink(
                new Uri($"{currentUrl.GetLeftPart(UriPartial.Authority)}{_urlResolver.GetUrl(currentPage.ContentLink)}", UriKind.RelativeOrAbsolute),
                "text/html"));

            // Add paging link controls
            if (collection.PageNumber != 1 && collection.TotalMatching > 0)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page", "1"), "first", null, null, 0));
            }

            if (collection.PageNumber != 1)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page", $"{page - 1}"), "previous", null, null, 0));
            }

            if (collection.PageNumber * collection.PageSize < collection.TotalMatching)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page", $"{page + 1}"), "next", null, null, 0));
            }

            if (collection.PageNumber * collection.PageSize < collection.TotalMatching)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page",
                    $"{Math.Ceiling((decimal)collection.TotalMatching / collection.PageSize)}"), "last", null, null, 0));
            }

            feed.AddMediaNamespace();

            return feed;
        }

        private SyndicationItem ConvertContentForRss(PublicContentPage publicContentPage, string currentLeftPart)
        {
            DateTime pubDate;
            if (publicContentPage.StartPublish.HasValue)
            {
                DateTime.TryParseExact(publicContentPage.StartPublish.Value.ToString("ddd, dd MMM yyyy HH:mm:ss zzz"),
                    "ddd, dd MMM yyyy HH:mm:ss zzz", CultureInfo.InvariantCulture, DateTimeStyles.None, out pubDate);
            }
            else
            {
                pubDate = DateTime.Now;
            }

            // Generate preamble string
            var preamble = string.Empty;

            if (publicContentPage is NewsItemBasePage)
            {
                if (publicContentPage is NewsItemBasePage newsItemBasePage && newsItemBasePage.PreambleHtml != null)
                    preamble = newsItemBasePage.PreambleHtml.ToString();
            }
            else
            {
                preamble = publicContentPage.Preamble;
            }

            // If preamble does not exist, fallback to heading & page name.
            if (string.IsNullOrWhiteSpace(preamble))
            {
                preamble = !string.IsNullOrWhiteSpace(publicContentPage.Heading) ? publicContentPage.Heading : publicContentPage.Name;
            }

            var item = new SyndicationItem()
            {
                Id = new Uri($"{currentLeftPart}{_urlResolver.GetUrl(publicContentPage.ContentLink)}", UriKind.RelativeOrAbsolute).ToString(),

                Title = SyndicationContent.CreatePlaintextContent(!string.IsNullOrWhiteSpace(publicContentPage.Heading) ? publicContentPage.Heading : publicContentPage.Name),

                Summary = SyndicationContent.CreateHtmlContent(preamble),

                // Find last updated time with fallback
                LastUpdatedTime = publicContentPage.Changed != DateTime.MinValue && publicContentPage.StartPublish.HasValue
                                                                                 && DateTime.Compare(publicContentPage.Changed, publicContentPage.StartPublish.Value) > 0 ? publicContentPage.Changed
                    : pubDate,

                PublishDate = pubDate,

                Copyright = new TextSyndicationContent(
                    string.Format("© {0} - {1}", DateTime.Now.Year, WebApiConstants.BlogRssCopyRight))
            };

            item.Links.Add(SyndicationLink.CreateAlternateLink(
                new Uri($"{currentLeftPart}{_urlResolver.GetUrl(publicContentPage.ContentLink)}", UriKind.RelativeOrAbsolute),
                "text/html"));

            AddAuthorsToSyndication(item, publicContentPage, currentLeftPart);

            item.Categories.AddRange(GetCategories(publicContentPage));

            item.SetThumbnail(publicContentPage, 160, 90);

            return item;
        }

        /// <summary>
        /// Get and Set Authors and Contributors. If there are multiple authors add them as contributors with default authors.
        /// </summary>
        private void AddAuthorsToSyndication(SyndicationItem syndicateItem, PublicContentPage publicContentPage, string currentLeftPart)
        {
            var defaultAuthor = GetDefaultAuthor(publicContentPage, currentLeftPart);
            syndicateItem.Authors.Add(defaultAuthor);
            syndicateItem.Contributors.Add(defaultAuthor);
        }

        /// <summary>
        /// Gets the contributors of public content page.
        /// </summary>
        private SyndicationPerson GetDefaultAuthor(PublicContentPage publicContentPage, string currentLeftPart)
        {
            return new SyndicationPerson
            {
                Name = "Ericsson"
            };
        }

        /// <summary>
        /// Gets the categories.
        /// </summary>
        private List<SyndicationCategory> GetCategories(PublicContentPage publicContentPage)
        {
            var result = new List<SyndicationCategory>();

            // Get list of Tag Page.
            if (publicContentPage.ContentTags != null)
            {
                var catList = _contentLocator.GetPages<TagPage>(publicContentPage.ContentTags);
                if (catList != null && catList.Any())
                {
                    result.AddRange(catList.Select(t => new SyndicationCategory(t.Name)));
                }
            }

            return result;
        }
    }
}
