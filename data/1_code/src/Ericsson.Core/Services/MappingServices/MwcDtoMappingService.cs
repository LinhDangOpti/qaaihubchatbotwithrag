using EPiServer;
using EPiServer.Globalization;
using EPiServer.Web.Routing;
using Ericsson.Application.Contracts.SessionSpeaker.Dtos;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.MappingServices;
using System.Linq;
namespace Ericsson.Core.Services.MappingServices
{
    public class MwcDtoMappingService(IUrlResolver urlResolver, IContentLoader contentLoader) : IMwcDtoMappingService
    {
        public SpeakerDto CreateSpeakerDto(SpeakerPage speakerPage)
        {
            return new SpeakerDto
            {
                Title = StringHelpers.StripHtmlWithHtmlDecode(speakerPage.SpeakerName?.ToString()),
                Role = speakerPage.Title,
                Description = speakerPage.GetShortAbout(),
                Image = speakerPage.Image,
                ImageAltText = speakerPage.ImageAltText,
                Url = urlResolver.GetUrl(speakerPage.ContentLink),
                TagNames = speakerPage.GetCategoryTagNames(ContentLanguage.PreferredCulture, true)
            };
        }
        public SessionDto CreateSessionDto(SessionPage sessionPage)
        {
            var result = new SessionDto
            {
                Description = sessionPage.Preamble,
                Title = StringHelpers.StripHtmlWithHtmlDecode(sessionPage.EventHeading?.ToString()),
                DateString = sessionPage.GetSessionStartTimeString(),
                Url = urlResolver.GetUrl(sessionPage.ContentLink),
                EventHostedBy =  sessionPage.EventHostedBy,
                EventLocation = sessionPage.EventLocation
            };

            var tags = sessionPage.GetCategoryTagPages(ContentLanguage.PreferredCulture, true);
            result.Tags = tags.Select(tag => new TagDto
            {
                Name = tag.GetTagPageHeading(),
                ContentId = tag.ContentLink.ID
            }).ToList();

            var speakerPages = contentLoader.GetItems<SpeakerPage>(sessionPage.Speakers, ContentLanguage.PreferredCulture, true);
            foreach ( var speakerPage in speakerPages)
            {
                var speakerName = StringHelpers.StripHtmlWithHtmlDecode(speakerPage.SpeakerName?.ToString());
                if (!string.IsNullOrEmpty(speakerName))
                {
                    result.SpeakerNames.Add(speakerName);
                }
            }
            return result;
        }
    }
}