using EPiServer.Core;
using Ericsson.Application.Contracts.SessionSpeaker.Dtos;
using System.Collections.Generic;
namespace Ericsson.Core.Models.ViewModels.Pages.Speaker
{
    public class SpeakerViewModel
    {
        public SpeakerViewModel(SpeakerDto speakerDto)
        {
            Title = speakerDto.Title;
            Role = speakerDto.Role;
            Description = speakerDto.Description;
            Image = speakerDto.Image;
            ImageAltText = speakerDto.ImageAltText;
            Url = speakerDto.Url;
            TagNames = speakerDto.TagNames;
        }
        public string Title { get; set; }
        public string Role { get; set; }
        public string Description { get; set; }
        public ContentReference Image { get; set; }
        public string ImageAltText { get; set; }
        public string Url { get; set; }
        public List<string> TagNames { get; set; }
        /// <summary>
        /// This flag is used to determine the view call from speaker page not a partial component
        /// </summary>
        public bool IsPartialView { get; set; }
        /// <summary>
        /// Index of the speaker in the list. This index is used for staggered layout
        /// </summary>
        public int Index { get; set; }
    }
}