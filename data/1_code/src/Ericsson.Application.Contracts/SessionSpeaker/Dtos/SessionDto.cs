namespace Ericsson.Application.Contracts.SessionSpeaker.Dtos
{
    public class SessionDto
    {
        public string Title { get; set; }
        public string DateString { get; set; }
        public string Url { get; set; }
        public List<TagDto> Tags { get; set; } = [];
        public List<string> SpeakerNames { get; set; } = [];
        public string Description { get; set; }
        
        public string EventLocation { get; set; }
        
        public string EventHostedBy { get; set; }
    }

    public class TagDto
    {
        public string Name { get; set; }
        public int ContentId { get; set; }
    }
}
