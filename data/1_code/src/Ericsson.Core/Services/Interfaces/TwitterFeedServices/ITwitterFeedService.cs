using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.TwitterFeedServices
{
    public interface ITwitterFeedService
    {
        List<TwitterFeedReadModel> GetFeeds(TwitterGetFeedInput input);
    }
}