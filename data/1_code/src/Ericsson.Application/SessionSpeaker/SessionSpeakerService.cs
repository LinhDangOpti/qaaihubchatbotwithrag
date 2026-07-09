using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using Ericsson.Application.Contracts.SessionSpeaker;
using Ericsson.Application.Contracts.SessionSpeaker.Dtos;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.MappingServices;

namespace Ericsson.Application.SessionSpeaker
{
    public class SessionSpeakerService(IClient client, ICachingProviderFactory cachingProviderFactory, IContentLoader contentLoader, IMwcDtoMappingService dtoMappingService) : ISessionSpeakerService
    {
        private readonly IWebsiteCache _cache = cachingProviderFactory.Create();

        public async Task<List<SessionDto>> GetRelatedSessions(int speakerPageContentId)
        {
            // Get sessions contains current speaker
            var result = new List<SessionDto>();
            var sessionPages = await GetRelatedSessionPages(speakerPageContentId);
            if (!sessionPages.Any())
            {
                return result;
            }
            foreach (var page in sessionPages)
            {
                result.Add(dtoMappingService.CreateSessionDto(page));
            }
            return result;
        }
        public List<SpeakerDto> GetRelatedSpeakers(int speakerPageContentId, int parentContentId)
        {
            return contentLoader.GetChildren<SpeakerPage>(new ContentReference(parentContentId))
                .Where(page => page.ContentLink.ID != speakerPageContentId)
                .Select(dtoMappingService.CreateSpeakerDto).ToList();
        }

        /// <summary>
        /// Retrieves a list of session pages that are associated with the specified speaker.
        /// </summary>
        /// <param name="speakerPageContentId">The content ID of the speaker page used to find related session pages.</param>
        /// <returns>A list of session pages linked to the specified speaker. Returns an empty list if no related session pages
        /// are found.</returns>
        private async Task<List<SessionPage>> GetRelatedSessionPages(int speakerPageContentId)
        {
            var cacheKey = $"SpeakerService_GetRelatedSessionPages_{speakerPageContentId}";
            if (_cache.TryGet<List<SessionPage>>(cacheKey, out var result))
            {
                return result;
            }
            var searchResult = await client.Search<SessionPage>()
                .Filter(x => x.Speakers.MatchContained(speaker => speaker.ID, speakerPageContentId))
                .ApplyCommonFilter()
                .FilterForVisitor()
                .AddCurrentSiteFilter()
                .GetContentResultAsync();
            var sessionPages = searchResult.Items.ToList();
            if (sessionPages.Any())
            {
                _cache.Insert(cacheKey, sessionPages, _cache.GetCacheEvictionPolicy());
            }
            return sessionPages;
        }
    }
}