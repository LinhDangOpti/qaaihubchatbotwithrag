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

namespace Ericsson.Website.Controllers.Blocks;

public class EventTopicPagePartialComponent(LocalizationService localizationService) : AsyncPageComponentBase<EventTopicPage>
{
    protected override Task<IViewComponentResult> ViewComponentResultAsync(EventTopicPage currentContent)
    {
        var model = new EventTopicPageCardItemModel
        {
            Description = currentContent.GetShortAbout(),
            Tags = [],
            Title = currentContent.TopicHeading?.ToString().StripHtml(),
            CurrentEventTopicPage = currentContent,
            ListingImageData = currentContent.GetListingImageWithFallback()
        };

        var viewEventTopicPageLinkText = localizationService.GetString("/EventTopicPage/ViewTopicLinkText");

        model.LinkItem = new ListItemModel
        {
            LinkUrl = currentContent.GetFriendlyUrl(),
            LinkText = string.IsNullOrWhiteSpace(viewEventTopicPageLinkText)
                ? currentContent.Name
                : viewEventTopicPageLinkText,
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