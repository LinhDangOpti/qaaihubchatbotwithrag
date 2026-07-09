using System.Linq;
using System.Threading.Tasks;
using EPiServer.Find.Helpers.Text;
using EPiServer.Framework.Localization;
using EPiServer.Globalization;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Models.ViewModels.PageCards;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Blocks
{
    public class SessionPagePartialComponent : AsyncPageComponentBase<SessionPage>
    {
        private readonly LocalizationService _localizationService;

        public SessionPagePartialComponent(LocalizationService localizationService)
        {
            _localizationService = localizationService;
        }

        protected override Task<IViewComponentResult> ViewComponentResultAsync(SessionPage currentContent)
        {
            var model = new SessionPageCardItemModel
            {
                Description = currentContent.Preamble,
                Tags = [],
                Title = currentContent.EventHeading?.ToString().StripHtml(),
                DateString = currentContent.GetSessionStartTimeString()
            };

            var speakers = currentContent.GetSpeakerPages(ContentLanguage.PreferredCulture, true);
            model.Speakers = speakers.Select(s => new SpeakerModel
            {
                Name = s.SpeakerName?.ToHtmlString().StripHtml(),
                Id = s.ContentLink.ID
            }).Where(s => !string.IsNullOrWhiteSpace(s.Name)).ToList();

            var speakerTranslateKey = "/SessionPage/SpeakerHeading";
            if (speakers.Count > 1)
            {
                speakerTranslateKey = "/SessionPage/SpeakersHeading";
            }

            var authorLabel = _localizationService.GetString(speakerTranslateKey);
            var viewSessionLinkText = _localizationService.GetString("/SessionPage/ViewSessionLinkText");

            model.AuthorLabel = authorLabel;
            
            model.LocationHeading = _localizationService.GetString("/SessionPage/LocationHeading");
            model.EventLocation = currentContent.EventLocation;
            
            model.EventHostedByHeading = _localizationService.GetString("/SessionPage/EventHostedByHeading");
            model.EventHostedBy = currentContent.EventHostedBy;
            
            model.LinkItem = new ListItemModel
            {
                LinkUrl = currentContent.GetFriendlyUrl(),
                LinkText = string.IsNullOrWhiteSpace(viewSessionLinkText)
                    ? currentContent.Name
                    : viewSessionLinkText,
            };

            var tags = currentContent.GetCategoryTagPages(ContentLanguage.PreferredCulture, true);
            model.Tags = tags.Select(s => new TagModel
            {
                Name = s.GetPageListingHeading(),
                ContentId = s.ContentLink.ID
            }).ToList();

            return base.ViewComponentResultAsync(currentContent, model);
        }
    }
}