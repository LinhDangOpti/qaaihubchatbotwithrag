using Ericsson.Application.Contracts.SessionSpeaker.Dtos;
using Ericsson.Core.Models.Pages;
namespace Ericsson.Core.Services.Interfaces.MappingServices
{
    public interface IMwcDtoMappingService
    {
        SpeakerDto CreateSpeakerDto(SpeakerPage speakerPage);
        SessionDto CreateSessionDto(SessionPage sessionPage);
    }
}