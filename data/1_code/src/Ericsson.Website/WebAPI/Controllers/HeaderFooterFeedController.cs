using EPiServer;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.ContentAreaToStringRenderers;
using Ericsson.Core.Services.Interfaces.CustomViewRenderers;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Business;
using Global = Ericsson.Core.Global;

namespace Ericsson.Website.WebApi.Controllers
{
    public class HeaderFooterFeedController : BaseApiController
    {
        private readonly IContentRepository _contentRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly IUrlResolver _urlResolver;
        private readonly IContentAreaToStringRenderer _contentAreaToStringRenderer;
        private readonly ICustomViewRenderer _partialViewRenderer;

        public HeaderFooterFeedController(
            IContentRepository contentRepository,
            ISettingRepository settingRepository,
            IUrlResolver urlResolver,
            IContentAreaToStringRenderer contentAreaToStringRenderer,
            ICustomViewRenderer partialViewRenderer)
        {
            _contentRepository = contentRepository;
            _settingRepository = settingRepository;
            _urlResolver = urlResolver;
            _contentAreaToStringRenderer = contentAreaToStringRenderer;
            _partialViewRenderer = partialViewRenderer;
        }

        [Route("api/getMegaMenuFeed")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetMegaMenuFeed()
        {
            HeaderFooterFeedModel headerFooterFeedModel = new HeaderFooterFeedModel();

            var startPage = _contentRepository.Get<PublicContentPage>(ContentReference.StartPage);

            var topNavigationModel = MenuHelpers.GetMegaMenu(startPage);

            IList<NavigationFeedModel> data = new List<NavigationFeedModel>();

            int colOrder = 1;

            foreach (var item in topNavigationModel.AllItems)
            {
                NavigationFeedModel itemFeedModel = new NavigationFeedModel
                {
                    LinkText = item.Title,
                    LinkUrl = ModelConversionHelper.BuildAbsoluteUrl(MenuHelpers.GetMenuLink(item)),
                    ColumnNumber = colOrder,
                    SubItems = ModelConversionHelper.PopulateSubMenuItem(item.SubItems, false)
                };

                data.Add(itemFeedModel);

                colOrder++;
            }

            headerFooterFeedModel.Data = data;
            headerFooterFeedModel.Result = true;

            return Ok(new { results = headerFooterFeedModel });
        }

        [Route("api/getFooterFeed")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetFooterFeed()
        {
            var settingPage = _settingRepository.SiteSettings;

            if (settingPage != null)
            {
                var footerFeedModel = new FooterFeedModel
                {
                    FirstColumnTitle = settingPage.FooterColumn1Heading,
                    FirstColumnLinks = settingPage.FooterColumn1Links?.Select(x => new LinkItemModel
                    {
                        Text = x.Text,
                        Link = ModelConversionHelper.BuildAbsoluteUrl(_urlResolver.GetUrl(x.Href))
                    }).ToList(),
                    SecondColumnTitle = settingPage.FooterColumn2Heading,
                    SecondColumnLinks = settingPage.FooterColumn2Links?.Select(x => new LinkItemModel
                    {
                        Text = x.Text,
                        Link = ModelConversionHelper.BuildAbsoluteUrl(_urlResolver.GetUrl(x.Href))
                    }).ToList(),
                    ThirdColumnTitle = settingPage.FooterColumn3Heading,
                    ThirdColumnLinks = settingPage.FooterColumn3Links?.Select(x => new LinkItemModel
                    {
                        Text = x.Text,
                        Link = ModelConversionHelper.BuildAbsoluteUrl(_urlResolver.GetUrl(x.Href))
                    }).ToList(),
                    FourthColumnTitle = settingPage.FooterColumn4Heading,
                    FourthColumnLinks = _contentAreaToStringRenderer.Render(settingPage.FooterColumn4Links),
                    FacebookLink = ModelConversionHelper.GetSocialLinkItemModel(settingPage.FacebookFooterLink, SocialType.Facebook),
                    LinkedinLink = ModelConversionHelper.GetSocialLinkItemModel(settingPage.LinkedinFooterLink, SocialType.LinkedIn),
                    TwitterLink = ModelConversionHelper.GetSocialLinkItemModel(settingPage.TwitterFooterLink, SocialType.Twitter),
                    BottomText = settingPage.FooterBottomText.ConvertFriendlyUrlInXhtmlString(),
                };

                return Ok(new { results = footerFeedModel });
            }

            return Ok(new { results = "" });
        }

        [Route("api/getFooterAsHtmlFeed")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public async Task<IActionResult> GetFooterAsHtmlFeedAsync()
        {
            var settingPage = _settingRepository.SiteSettings;

            if (settingPage != null)
            {
                FooterModel footerModel = new FooterModel
                {
                    FirstColumnTitle = settingPage.FooterColumn1Heading,
                    FirstColumnLinks = settingPage.FooterColumn1Links,
                    SecondColumnTitle = settingPage.FooterColumn2Heading,
                    SecondColumnLinks = settingPage.FooterColumn2Links,
                    ThirdColumnTitle = settingPage.FooterColumn3Heading,
                    ThirdColumnLinks = settingPage.FooterColumn3Links,
                    FourthColumnTitle = settingPage.FooterColumn4Heading,
                    FourthColumnLinks = settingPage.FooterColumn4Links,
                    FacebookLink = SocialMediaHelper.GetSocialMediaLinkItem(settingPage.FacebookFooterLink, SocialType.Facebook),
                    LinkedinLink = SocialMediaHelper.GetSocialMediaLinkItem(settingPage.LinkedinFooterLink, SocialType.LinkedIn),
                    TwitterLink = SocialMediaHelper.GetSocialMediaLinkItem(settingPage.TwitterFooterLink, SocialType.Twitter),
                    BottomText = settingPage.FooterBottomText
                };

                var footerHtml = await _partialViewRenderer.RenderToStringAsync("~/Views/Shared/PagePartials/Footer.cshtml", footerModel, true);

                if (!string.IsNullOrEmpty(footerHtml))
                {
                    //replace relative path by absolute url
                    footerHtml = footerHtml.Replace("href=\"/", $"href=\"{Request.GetAuthorityPart()}/");

                    var doc = new HtmlDocument();
                    doc.LoadHtml(footerHtml);

                    var footerColumnNodes = doc.DocumentNode.SelectNodes("//div[@class='footer-links-item footer-links']");

                    FooterHtmlFeedModel data = new FooterHtmlFeedModel
                    {
                        SocialMedia = doc.DocumentNode.SelectSingleNode("//div[@class='footer-icons__social']").OuterHtml,
                        BottomText = settingPage.FooterBottomText.ConvertFriendlyUrlInXhtmlString()
                    };

                    if (footerColumnNodes != null && footerColumnNodes.Any())
                    {
                        for (int i = 0; i < footerColumnNodes.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    data.FirstColumn = footerColumnNodes[0] == null ? "" : footerColumnNodes[0].OuterHtml;
                                    break;
                                case 1:
                                    data.SecondColumn = footerColumnNodes[1] == null ? "" : footerColumnNodes[1].OuterHtml;
                                    break;
                                case 2:
                                    data.ThirdColumn = footerColumnNodes[2] == null ? "" : footerColumnNodes[2].OuterHtml;
                                    break;
                                case 3:
                                    data.FourthColumn = footerColumnNodes[3] == null ? "" : footerColumnNodes[3].OuterHtml;
                                    break;
                            }
                        }
                    }

                    return Ok(new { results = data });
                }
            }

            return Ok(new { results = "" });
        }
    }
}