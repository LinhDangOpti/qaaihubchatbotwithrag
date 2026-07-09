using Ericsson.Application.Contracts.SessionSpeaker.Dtos;
using System.Collections.Generic;
namespace Ericsson.Core.Models.ViewModels.Pages.Speaker
{
    public class SessionViewModel
    {
        public SessionViewModel(SessionDto session)
        {
            Title = session.Title;
            DateString = session.DateString;
            Url = session.Url;
            Tags = session.Tags;
            SpeakerNames = session.SpeakerNames;
            Description = session.Description;
            EventLocation = session.EventLocation;
            EventHostedBy = session.EventHostedBy;
        }
        public string Title { get; set; }
        public string DateString { get; set; }
        
        public string EventLocation { get; set; }
        
        public string EventHostedBy { get; set; }
        
        public string Url { get; set; }
        public List<TagDto> Tags { get; set; } = [];
        public List<string> SpeakerNames { get; set; } = [];
        public string Description { get; set; }
    }
}