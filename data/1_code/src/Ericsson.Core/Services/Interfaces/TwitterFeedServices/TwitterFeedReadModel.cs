using EPiServer;
using System;

namespace Ericsson.Core.Services.Interfaces.TwitterFeedServices
{
    public class TwitterFeedReadModel
    {
        public string Text { get; set; }
        public string ScreenName { get; set; }
        public Url Source { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}