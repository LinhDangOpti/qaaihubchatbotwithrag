using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using EPiServer;
using Ericsson.Core.Services.Interfaces.FacebookFeedServices;
using Global = Ericsson.Core.Global;

namespace Ericsson.Website.WebApi.Models
{
    /// <summary>
    /// Model class for API controllers to get social media feeds.
    /// </summary>
    /// <seealso cref="WebApiModel" />
    public class SocialMediaFeedsModel : WebApiModel
    {
        public IList<FeedItem> SocialMediaFeeds { get; set; }
    }

    public class FeedItem
    {
        public FacebookPostInfo FacebookPost { get; set; }
        public LinkedInPostInfo LinkedInPost { get; set; }
        public TweetInfo TweetPost { get; set; }
        public DateTime PostedDate { get; set; }

        public bool IsFacebookPost => FacebookPost != null;
        public bool IsLinkedInPost => LinkedInPost != null;
        public bool IsTweetPost => TweetPost != null;
    }

    public class LinkedInPostInfo
    {
        public string Handle { get; set; }
        public string DisplayName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string SubmittedUrl { get; set; }
        public DateTime TimeStamp { get; set; }

        public string FormattedTimestamp => TimeStamp.ToString(Global.DateTimeFormats.DateOnlyFormat);

        public bool HasTitle => !string.IsNullOrWhiteSpace(Title);
    }

    public class TweetInfo
    {
        public string AccountName { get; set; }
        public string FromUser { get; set; }
        public string TwitterString { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ScreenName { get; set; }
        public EPiServer.Url Url { get; set; }

        public string ElapsedTime
        {
            get
            {
                var finalElapsedTimeStr = "";
                var totalHrsPassed = Convert.ToInt32(DateTime.Now.Subtract(CreatedAt).TotalHours);
                if (totalHrsPassed > 0)
                {
                    var totalHrsPassedStr = totalHrsPassed < 10 ? "0" + totalHrsPassed : "" + totalHrsPassed;
                    finalElapsedTimeStr += totalHrsPassedStr + " hrs";
                }

                return finalElapsedTimeStr;
            }
        }

        public string FormattedTimestamp => CreatedAt.ToString(Global.DateTimeFormats.DateOnlyFormat);
    }
}