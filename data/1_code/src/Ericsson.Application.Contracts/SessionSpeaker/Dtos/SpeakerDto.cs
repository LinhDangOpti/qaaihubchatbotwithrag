using EPiServer.Core;

namespace Ericsson.Application.Contracts.SessionSpeaker.Dtos
{
    public class SpeakerDto()
    {
        public string Title { get; set; }
        public string Role { get; set; }
        public string Description { get; set; }
        public ContentReference Image { get; set; }
        public string ImageAltText { get; set; }
        public string Url { get; set; }
        public List<string> TagNames { get; set; }
    }
}
