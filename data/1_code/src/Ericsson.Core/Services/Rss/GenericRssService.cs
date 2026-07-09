using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel.Syndication;
using EPiServer;
using EPiServer.Web.Routing;
using Ericsson.Configuration.Kaltura;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.PodcastRss;
using Ericsson.Core.Models.ViewModels.Paging;
using static Ericsson.Core.Global;


namespace Ericsson.Core.Services.Rss
{
    /// <summary>
    /// Service for generating RSS and Podcast RSS feeds.
    /// </summary>
    public class GenericRssService : IGenericRssService
    {
        private readonly IUrlResolver _urlResolver;
        private readonly ContentLocator _contentLocator;
        private readonly IContentRepository _contentRepository;
        private readonly KalturaSection _kalturaSection;

        public GenericRssService(
            IUrlResolver urlResolver,
            ContentLocator contentLocator,
            IContentRepository contentRepository,
            KalturaSection kalturaSection)
        {
            _urlResolver = urlResolver;
            _contentLocator = contentLocator;
            _contentRepository = contentRepository;
            _kalturaSection = kalturaSection;
        }

        /// <summary>
        /// Creates the syndication feed for specific content type with filters and paging.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="currentPage">The current request page.</param>
        /// <param name="collection">The collection of filtered content</param>
        /// <param name="currentUrl">The current request URL.</param>
        /// <param name="page">The page number.</param>
        /// <returns></returns>
        public SyndicationFeed CreateSyndicationFeed<T>(PublicContentPage currentPage, PagedResultModel<T> collection,
            Uri currentUrl, int page = 1) where T : PublicContentPage
        {
            SyndicationFeed feed = new SyndicationFeed()
            {
                Id = currentUrl.ToString(),
                Title = SyndicationContent.CreatePlaintextContent(!string.IsNullOrWhiteSpace(currentPage.Heading)
                    ? currentPage.Heading
                    : currentPage.Name),
                Copyright = SyndicationContent.CreatePlaintextContent(
                    $"© {DateTime.Now.Year} - {WebApiConstants.BlogRssCopyRight}"),
                Language = currentPage.Language.Name,
            };

            var items = collection.Items.Select(t =>
                ConvertContentForRss(t, currentUrl.GetLeftPart(UriPartial.Authority)));
            feed.Items = items;

            // Self link (Required) - The URL for the syndication feed.
            feed.Links.Add(SyndicationLink.CreateSelfLink(currentUrl, "application/rss+xml"));

            feed.Links.Add(SyndicationLink.CreateAlternateLink(
                new Uri($"{currentUrl.GetLeftPart(UriPartial.Authority)}{_urlResolver.GetUrl(currentPage.ContentLink)}",
                    UriKind.RelativeOrAbsolute),
                "text/html"));

            // Add paging link controls
            if (collection.PageNumber != 1 && collection.TotalMatching > 0)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page", "1"), "first", null,
                    null, 0));
            }

            if (collection.PageNumber != 1)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page", $"{page - 1}"),
                    "previous", null, null, 0));
            }

            if (collection.PageNumber * collection.PageSize < collection.TotalMatching)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page", $"{page + 1}"),
                    "next", null, null, 0));
            }

            if (collection.PageNumber * collection.PageSize < collection.TotalMatching)
            {
                feed.Links.Add(new SyndicationLink(UrlHelpers.UpdateQueryString(currentUrl, "page",
                        $"{Math.Ceiling((decimal)collection.TotalMatching / collection.PageSize)}"), "last", null, null,
                    0));
            }

            return feed;
        }

        /// <summary>
        /// Creates the syndication feed for specific content type with filters and paging.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="currentPage">The current request page.</param>
        /// <param name="collection">The collection of filtered content</param>
        /// <param name="currentUrl">The current request URL.</param>
        /// <param name="page">The page number.</param>
        /// <returns></returns>
        public ItunesSyndicationFeed CreateSyndicationPodcastRssFeed<T>(PublicContentPage currentPage,
            PagedResultModel<T> collection, Uri currentUrl, int page = 1) where T : PublicContentPage
        {
            var preamble = currentPage.Preamble;
            if (string.IsNullOrWhiteSpace(preamble))
            {
                // If preamble does not exist, fallback to heading & page name.
                preamble = !string.IsNullOrWhiteSpace(currentPage.Heading) ? currentPage.Heading : currentPage.Name;
            }

            var paras = string.Join(string.Empty, currentUrl.ToString().Split('?').Skip(1));

            var itunesSyndicationFeed = new ItunesSyndicationFeed
            {
                CopyrightFeed = WebApiConstants.PodcastRssCopyRight,
                LanguageFeed = currentPage.Language.Name,
                TitleFeed = !string.IsNullOrWhiteSpace(currentPage.Heading) ? currentPage.Heading : currentPage.Name,
                DescriptionFeed = preamble,
                LinkFeed = new Uri(
                    $"{currentUrl.GetLeftPart(UriPartial.Authority)}{_urlResolver.GetUrl(currentPage.ContentLink)}",
                    UriKind.RelativeOrAbsolute) + "?" + paras,
                PubDateFeed = (currentPage.StartPublish ?? DateTime.Now).ToRssFeedString(),
                ImageUrlFeed = currentPage.ShareImage != null
                    ? new Uri(
                        $"{currentUrl.GetLeftPart(UriPartial.Authority)}{_urlResolver.GetUrl(currentPage.ShareImage)}",
                        UriKind.RelativeOrAbsolute).ToString()
                    : "",
                KeywordFeed = currentPage.MetaKeywords != null ? string.Join(",", currentPage.MetaKeywords) : "",
                CategoryFeed = WebApiConstants.PodcastRssCategory,
                ExplicitFeed = WebApiConstants.PodcastRssExplicitNo,
                OwnerEmailFeed = currentPage.ContentOwnerEmail,
                Author = WebApiConstants.PodcastRssAuthor
            };

            var itunesItems = collection.Items
                .Select(t => ConvertContentForPodcastRss(t, currentUrl.GetLeftPart(UriPartial.Authority))).ToList();
            itunesSyndicationFeed.ItunesItems = itunesItems;

            return itunesSyndicationFeed;
        }

        /// <summary>
        /// Converts the public content page to Syndication Item (RSS).
        /// </summary>
        /// <param name="publicContentPage">The specific content type will be converted for RSS.</param>
        /// <param name="currentLeftPart">The current left part of the url.</param>
        /// <returns></returns>
        private SyndicationItem ConvertContentForRss(PublicContentPage publicContentPage, string currentLeftPart)
        {
            DateTime pubDate;
            string listHeading = "";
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
            var preamble = publicContentPage.Preamble;
            if (string.IsNullOrWhiteSpace(preamble))
            {
                // If preamble does not exist, fallback to heading & page name.
                preamble = !string.IsNullOrWhiteSpace(publicContentPage.Heading)
                    ? publicContentPage.Heading
                    : publicContentPage.Name;
            }

            if (publicContentPage is ListablePage listablePage)
            {
                listHeading = listablePage.ListHeading;
            }

            SyndicationItem item = new SyndicationItem()
            {
                Id = new Uri($"{currentLeftPart}{_urlResolver.GetUrl(publicContentPage.ContentLink)}",
                    UriKind.RelativeOrAbsolute).ToString(),
                Title = SyndicationContent.CreatePlaintextContent(!string.IsNullOrEmpty(listHeading) ? listHeading :
                    !string.IsNullOrWhiteSpace(publicContentPage.Heading) ? publicContentPage.Heading :
                    publicContentPage.Name),

                Summary = SyndicationContent.CreatePlaintextContent(preamble),

                // Find last updated time with fallback
                LastUpdatedTime = publicContentPage.Changed != DateTime.MinValue &&
                                  publicContentPage.StartPublish.HasValue
                                  && DateTime.Compare(publicContentPage.Changed, publicContentPage.StartPublish.Value) >
                                  0
                    ? publicContentPage.Changed
                    : pubDate,

                PublishDate = pubDate,

                Copyright = new TextSyndicationContent(
                    string.Format("© {0} - {1}", DateTime.Now.Year, WebApiConstants.BlogRssCopyRight))
            };

            item.Links.Add(SyndicationLink.CreateAlternateLink(
                new Uri($"{currentLeftPart}{_urlResolver.GetUrl(publicContentPage.ContentLink)}",
                    UriKind.RelativeOrAbsolute),
                "text/html"));

            AddAuthorsToSyndication(item, publicContentPage, currentLeftPart);

            item.Categories.AddRange(GetCategories(publicContentPage));

            return item;
        }

        /// <summary>
        /// Converts the public content page to Syndication Item (RSS).
        /// </summary>
        /// <param name="publicContentPage">The specific content type will be converted for RSS.</param>
        /// <param name="currentLeftPart">The current left part of the url.</param>
        /// <returns></returns>
        private ItunesItem ConvertContentForPodcastRss(PublicContentPage publicContentPage, string currentLeftPart)
        {
            var imageUrlItem = "";
            var videoId = "";
            var listHeading = "";

            var fileTypeItem = WebApiConstants.PodcastTypeAudio;
            var lengthFileItem = "";
            var durationItem = "";

            if (publicContentPage is VideoPage videoPage)
            {
                //populate image url
                if (videoPage.ListImage != null)
                {
                    imageUrlItem = new Uri($"{currentLeftPart}{_urlResolver.GetUrl(videoPage.ListImage)}",
                        UriKind.RelativeOrAbsolute).ToString();
                }
                else if (videoPage.MainImage != null)
                {
                    imageUrlItem = new Uri($"{currentLeftPart}{_urlResolver.GetUrl(videoPage.MainImage)}",
                        UriKind.RelativeOrAbsolute).ToString();
                }

                //populate video Id
                videoId = videoPage.QBankKalturaId ?? videoPage.VideoId;

                fileTypeItem = videoPage.IsAudio ? WebApiConstants.PodcastTypeAudio : WebApiConstants.PodcastTypeVideo;
            }
            else if (publicContentPage is PodcastPage podcastPage)
            {
                //populate image url
                if (podcastPage.ListImage != null)
                {
                    imageUrlItem = new Uri($"{currentLeftPart}{_urlResolver.GetUrl(podcastPage.ListImage)}",
                        UriKind.RelativeOrAbsolute).ToString();
                }
                else if (_contentRepository.TryGetPublishedContent<TagPage>(podcastPage.SeriesTag, out var seriesTag) &&
                         seriesTag.ShareImage.IsNotNullOrEmpty())
                {
                    imageUrlItem = new Uri($"{currentLeftPart}{_urlResolver.GetUrl(seriesTag.ShareImage)}",
                        UriKind.RelativeOrAbsolute).ToString();
                }

                //populate video Id
                videoId = podcastPage.QBankKalturaId ?? podcastPage.AudioId;
                if (podcastPage.AudioLength > 0)
                {
                    lengthFileItem = podcastPage.AudioLength.ToString();
                }

                if (podcastPage.AudioDuration > 0)
                {
                    durationItem = podcastPage.AudioDuration.ToString();
                }
            }

            if (publicContentPage is ListablePage listablePage)
            {
                listHeading = listablePage.ListHeading;
            }

            var itunesItem = new ItunesItem
            {
                TitleItem = !string.IsNullOrEmpty(listHeading) ? listHeading :
                    !string.IsNullOrWhiteSpace(publicContentPage.Heading) ? publicContentPage.Heading :
                    publicContentPage.Name,
                LinkItem = new Uri($"{currentLeftPart}{_urlResolver.GetUrl(publicContentPage.ContentLink)}",
                    UriKind.RelativeOrAbsolute).ToString(),
                ExplicitItem = WebApiConstants.PodcastRssExplicitNo,
                ImageUrlItem = imageUrlItem,
                GuidItem = publicContentPage.ContentGuid.ToString(),
                DurationItem = durationItem,
                LengthFileItem = lengthFileItem
            };

            itunesItem.PubDateItem = (publicContentPage.StartPublish ?? DateTime.Now).ToRssFeedString();

            // Generate preamble string
            var preamble = publicContentPage.Preamble;
            if (string.IsNullOrWhiteSpace(preamble))
            {
                // If preamble does not exist, fallback to heading & page name.
                preamble = !string.IsNullOrWhiteSpace(publicContentPage.Heading)
                    ? publicContentPage.Heading
                    : publicContentPage.Name;
            }

            // Use new QBankKalturaId with fallback to old VideoId.
            itunesItem.DescriptionItem = preamble;
            itunesItem.UrlFileItem = string.Format(WebApiConstants.PodcastVideoUrl, _kalturaSection.PartnerId, videoId);
            itunesItem.TypeFileItem = fileTypeItem;

            return itunesItem;
        }

        /// <summary>
        /// Get and Set Authors and Contributors. If there are multiple authors add them as contributors with default authors.
        /// </summary>
        /// <param name="syndicateItem"></param>
        /// <param name="publicContentPage">The specific content type.</param>
        /// <param name="currentLeftPart">The current left part of the url.</param>
        /// <returns></returns>
        private void AddAuthorsToSyndication(SyndicationItem syndicateItem, PublicContentPage publicContentPage,
            string currentLeftPart)
        {
            var authors = GetAuthors(publicContentPage, currentLeftPart);

            if (authors == null || authors.Count == 0)
            {
                syndicateItem.Authors.Add(GetDefaultAuthor(publicContentPage, currentLeftPart));
            }
            else if (authors.Count == 1)
            {
                syndicateItem.Authors.AddRange(authors);
            }
            else
            {
                syndicateItem.Authors.Add(GetDefaultAuthor(publicContentPage, currentLeftPart));
                syndicateItem.Contributors.AddRange(authors);
            }
        }

        /// <summary>
        /// Gets the contributors of public content page
        /// </summary>
        /// <param name="publicContentPage">The specific content type.</param>
        /// <param name="currentLeftPart">The current left part of the url.</param>
        /// <returns></returns>
        private List<SyndicationPerson> GetAuthors(PublicContentPage publicContentPage, string currentLeftPart)
        {
            var result = new List<SyndicationPerson>();

            if (publicContentPage is BlogPostPage blogPost)
            {
                if (blogPost.ContributorTags?.Any() == true)
                {
                    foreach (var tag in blogPost.ContributorTags)
                    {
                        if (_contentRepository.TryGetPublishedContent<ContributorPage>(tag, out var contributorPage))
                        {
                            var syndicationPerson = new SyndicationPerson
                            {
                                Name = contributorPage.Name == string.Empty ? "Ericsson Blog" : contributorPage.Name,
                                Uri = $"{currentLeftPart}{_urlResolver.GetUrl(contributorPage)}",
                                Email = contributorPage.Email
                            };

                            result.Add(syndicationPerson);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the contributors of public content page.
        /// </summary>
        /// <param name="publicContentPage">The specific content type.</param>
        /// <param name="currentLeftPart">The current left part of the url.</param>
        /// <returns></returns>
        private SyndicationPerson GetDefaultAuthor(PublicContentPage publicContentPage, string currentLeftPart)
        {
            return new SyndicationPerson
            {
                Name = CompanyName
            };
        }

        /// <summary>
        /// Gets the categories.
        /// </summary>
        /// <param name="publicContentPage">The specific content page.</param>
        /// <returns></returns>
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