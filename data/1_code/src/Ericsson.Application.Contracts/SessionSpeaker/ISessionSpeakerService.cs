using EPiServer.Core;
using Ericsson.Application.Contracts.SessionSpeaker.Dtos;
namespace Ericsson.Application.Contracts.SessionSpeaker
{
    public interface ISessionSpeakerService
    {
        /// <summary>
        /// Asynchronously retrieves a list of sessions that are related to the specified speaker.
        /// </summary>
        /// <param name="speakerPageContentId">Speaker page's content id</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see
        /// cref="SessionDto"/> objects associated with the specified speaker. The list is empty if no related
        /// sessions are found.</returns>
        Task<List<SessionDto>> GetRelatedSessions(int speakerPageContentId);
        /// <summary>
        /// Get all speakers excluding the current speaker page under speaker root folder, 
        /// </summary>
        /// <param name="speakerPageContentId">Current speaker page content id to exclude</param>
        /// <param name="parentContentId">Parent content id of the current speaker page</param>
        /// <returns>List of speaker model</returns>
        List<SpeakerDto> GetRelatedSpeakers(int speakerPageContentId, int parentContentId);
    }
}
