using EPiServer.Core;

namespace Ericsson.Core.Models.ViewModels
{
    public class PodcastAttendeeDataModel
    {
        public string Name { get; set; }

        public string Title { get; set; }

        public string Url { get; set; }

        public ContentReference Image { get; set; }

        public string ImageAltText { get; set; }

        public bool IsHost { get; set; }
    }
}