using EPiServer.Find.Helpers.Text;
using System;
using System.Linq;
using EPiServer.Globalization;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Models.ViewModels.PageCards;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Models.ViewModels.Pages.MwcPages;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages
{
    public class SessionPageController : PublicPageControllerBase<SessionPage>
    {
        public ActionResult Index(SessionPage currentPage)
        {
            var speakers = currentPage.GetSpeakerPages(ContentLanguage.PreferredCulture, true);

            var model = new SessionPageModel(currentPage)
            {
                DateString = currentPage.GetSessionStartTimeString()
            };
            model.Speakers = speakers.Select(s =>
            {
                var speakerHeading = s.SpeakerName?.ToString().StripHtml() ?? string.Empty;
                return new SpeakerDetailItem
                {
                    About = s.GetShortAbout(),
                    Heading = speakerHeading,
                    Title = s.Title,
                    ImageAltText = s.ImageAltText,
                    ImageReference = s.Image,
                    LinkItem = new ListItemModel
                    {
                        LinkText = string.IsNullOrWhiteSpace(model.SpeakerLinkText)
                            ? speakerHeading
                            : model.SpeakerLinkText,
                        LinkUrl = s.GetFriendlyUrl(),
                    },
                    Tags = s.GetCategoryTagPages(currentPage.Language, true).Select(t => new TagModel
                    {
                        ContentId = t.ContentLink.ID,
                        Name = t.GetPageListingHeading()
                    }).ToList()
                };
            }).ToList();
            model.PageHeroModel = new MwcPageHeroModel
            {
                EyebrowHeading = currentPage.EventTitle,
                Heading = currentPage.EventHeading,
                Preamble = currentPage.Preamble,
                SubMenuArea = currentPage.SubMenuArea,
                BreadcrumbLinks = ViewModelHelpers.GetBreadcrumbLinks(currentPage),
                OtherLanguages = MenuHelpers.GetLanguageVersions(currentPage),
            };

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}