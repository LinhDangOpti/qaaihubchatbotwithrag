using EPiServer;
using EPiServer.Core;
using EPiServer.Filters;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Blocks;
using Ericsson.Core.Models.ViewModels.Links;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EPiServer.Web;
using Ericsson.Core.Services.Interfaces.Caching;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Services.Implementations.Caching;

namespace Ericsson.Website.Controllers.Blocks
{
    public class ListEditorialBlockComponent : AsyncBlockComponentBase<ListEditorialBlock>
    {
        private readonly IContentLoader _contentLoader;
        private readonly IUrlResolver _urlResolver;

        /// <summary>
        /// The website cache instance
        /// </summary>
        private readonly IWebsiteCache _websiteCache;

        /// <summary>
        /// The non downloadable file extensions
        /// </summary>
        private List<string> _nonDownloadableExtensions = new List<string>
        {
            "asp", "aspx", "axd", "asx", "asmx", "ashx", "cfm", "yaws",
            "html", "htm", "xhtml", "jhtml", "jsp", "jspx", "wss", "do",
            "action", "pl", "php", "php4", "phtml", "py", "rb", "rhtml",
            "shtml", "rss", "cgi", "erb", "atom", "cfml", "adp", "r", "rjs", "hta", "htc"
        };

        public ListEditorialBlockComponent(IContentLoader contentLoader, IUrlResolver urlResolver, ICachingProviderFactory cachingProviderFactory)
        {
            _contentLoader = contentLoader;
            _urlResolver = urlResolver;
            _websiteCache = cachingProviderFactory.Create();
        }

        protected override Task<IViewComponentResult> InvokeComponentAsync(ListEditorialBlock currentContent)
        {
            var model = GetModel(currentContent);
            return base.ViewComponentResultAsync(currentContent, model);
        }

        /// <summary>
        /// Gets the list of contents from list editorial block.
        /// </summary>
        /// <returns></returns>
        private ListEditorialBlockViewModel GetModel(ListEditorialBlock currentBlock)
        {
            var cacheKey =
                $"ListEditorialBlockController.GetModel_language:{(currentBlock as ILocalizable)?.Language.Name}_blockId:{(currentBlock as IContent)?.ContentLink}";

            ListEditorialBlockViewModel blockModel;
            if (_websiteCache.Get(cacheKey) is ListEditorialBlockViewModel model)
            {
                blockModel = model;
            }
            else
            {
                var items = new List<ListItemModel>();

                // If root page is set, find all first level public pages under the root page
                if (!ContentReference.IsNullOrEmpty(currentBlock.RootPage)
                    && _contentLoader.TryGet<PageData>(currentBlock.RootPage, out var rootPage))
                {
                    var pages = new PageDataCollection(
                        _contentLoader.GetChildren<PageData>(currentBlock.RootPage));

                    // Get the root page's sort sub pages property
                    // Sort the child pages by that sort setting.
                    var sortSubPagesSetting = rootPage.ChildSortOrder;
                    new FilterSort(sortSubPagesSetting).Filter(pages);

                    foreach (var page in pages)
                    {
                        if (page is PublicContentPage publicContentPage)
                        {
                            var linkText = publicContentPage.GetPageListingHeading();
                            var itemModel = new ListItemModel
                            {
                                IsFile = false,
                                LinkText = linkText,
                                LinkTitle = linkText,
                                LinkUrl = _urlResolver.GetUrl(publicContentPage.ContentLink,
                                    publicContentPage.Language.Name, new UrlResolverArguments { ContextMode = ContextMode.Default }),
                                LinkFileExtension = "www",
                            };

                            items.Add(itemModel);
                        }
                    }
                }

                // Get links from Links property
                if (currentBlock.Links != null)
                {
                    foreach (var link in currentBlock.Links)
                    {
                        var listItem = new ListItemModel
                        {
                            LinkText = link.Text,
                            LinkUrl = _urlResolver.GetUrl(new UrlBuilder(link.Href), new UrlResolverArguments { ContextMode = ContextMode.Default }),
                            LinkTitle = link.Title,
                            LinkTarget = link.Target
                        };

                        if (listItem.LinkUrl == null)
                            continue;

                        var checkMailLink = listItem.LinkUrl.Contains("mailto:");

                        if (checkMailLink)
                        {
                            listItem.LinkUrl = link.Href;
                        }

                        var urlBuilder = new UrlBuilder(listItem.LinkUrl);

                        var publicContentPage = _urlResolver.Route(urlBuilder) as PublicContentPage;

                        if (publicContentPage == null)
                        {
                            // get file extension - avoid pdf link with #page directive at the end
                            var extUrl = listItem.LinkUrl;

                            if (extUrl != null)
                            {
                                if (extUrl.LastIndexOf('#') > 0)
                                {
                                    extUrl = extUrl.Substring(0, extUrl.LastIndexOf('#'));
                                }

                                if (extUrl.LastIndexOf('?') > 0)
                                {
                                    extUrl = extUrl.Substring(0, extUrl.LastIndexOf('?'));
                                }

                                // ~/link/ is the internal (unfriendly) url format of EPiServer Link Item.
                                // In case a page is deleted but the link to it still remain in the block, url resolver won't be able to route to the content
                                // and the unfriendly url will be returned.
                                if (!extUrl.StartsWith("~/link/", StringComparison.InvariantCultureIgnoreCase))
                                {
                                    var extInclDot = Path.GetExtension(extUrl);

                                    var ext = !string.IsNullOrEmpty(extInclDot) ? extInclDot.Substring(1) : null;

                                    listItem.IsFile = !string.IsNullOrEmpty(ext) &&
                                                      !_nonDownloadableExtensions.Contains(ext,
                                                          StringComparer.InvariantCultureIgnoreCase) &&
                                                      !checkMailLink;
                                    listItem.LinkFileExtension = listItem.IsFile ? ext : "www";

                                    if (listItem.IsFile)
                                    {
                                        listItem.LinkTarget = "_blank";
                                    }
                                }

                            }
                        }

                        items.Add(listItem);
                    }
                }

                // Set the status of request
                blockModel = new ListEditorialBlockViewModel(currentBlock) { Data = items };

                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, blockModel, _websiteCache.GetCacheEvictionPolicy());
            }

            return blockModel;
        }
    }
}