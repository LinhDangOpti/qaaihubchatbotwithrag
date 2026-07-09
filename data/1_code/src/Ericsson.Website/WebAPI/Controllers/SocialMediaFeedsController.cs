using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Services.Interfaces.FacebookFeedServices;
using Ericsson.Core.Services.Interfaces.TwitterFeedServices;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Global = Ericsson.Core.Global;

namespace Ericsson.Website.WebApi.Controllers
{
    /// <summary>
    /// Social media feeds API controller
    /// </summary>
    public class SocialMediaFeedsController : BaseApiController
    {
        private readonly IContentRepository _contentRepository;
        private readonly IContentLanguageAccessor _contentLanguageAccessor;
        private readonly IFacebookFeedService _facebookFeedService;
        private readonly ITwitterFeedService _twitterFeedService;

        public SocialMediaFeedsController(
            IContentRepository contentRepository,
            IContentLanguageAccessor contentLanguageAccessor,
            IFacebookFeedService facebookFeedService,
            ITwitterFeedService twitterFeedService)
        {
            _contentRepository = contentRepository;
            _contentLanguageAccessor = contentLanguageAccessor;
            _facebookFeedService = facebookFeedService;
            _twitterFeedService = twitterFeedService;
        }

        /// <summary>
        /// Gets the social media contents. This API call is used by Social Media Feeds block.
        /// </summary>
        /// <param name="lang">The language.</param>
        /// <param name="blockId">The block identifier (content reference Id).</param>
        /// <returns></returns>
        [Route("api/getSocialMediaFeeds")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public ActionResult<SocialMediaFeedsModel> GetSocialMediaFeeds([FromQuery] string lang, [FromQuery] int blockId)
        {
            if (string.IsNullOrEmpty(lang))
            {
                lang = "en";
            }

            _contentLanguageAccessor.SetPreferredCulture(lang);

            var model = new SocialMediaFeedsModel();

            var socialMediaFeedsBlock =
                _contentRepository.Get<IContent>(new ContentReference(blockId)) as SocialMediaFeedsBlock;

            if (socialMediaFeedsBlock != null)
            {
                var tuple = GetAllSocialMediaFeeds(socialMediaFeedsBlock);
                model.SocialMediaFeeds = GetAllSocialMediaFeedItems(socialMediaFeedsBlock, tuple);
            }
            else
                model.SocialMediaFeeds = new List<FeedItem>();

            model.Result = true;

            return Ok(model);
        }
        #region Private Methods

        private Tuple<List<FacebookPostInfo>, List<TweetInfo>> GetAllSocialMediaFeeds(
            SocialMediaFeedsBlock currentContent)
        {
            var pipeSeperatorChars = Global.PipeSeperator.ToCharArray();
            var commaSeperatorChars = Global.CommaSeperator.ToCharArray();

            #region Facebook Posts

            var allFacebookResults = new ConcurrentBag<FacebookPostInfo>();
            var facebookResults = new List<FacebookPostInfo>();

            #endregion

            #region Twitter Posts

            var allTweetResults = new ConcurrentBag<TweetInfo>();
            var tweetResults = new List<TweetInfo>();

            if (currentContent.TwitterMaxItems > 0)
            {
                if (currentContent.TwitterAccountName?.IndexOf(Global.PipeSeperator, StringComparison.Ordinal) > 0)
                {
                    Parallel.ForEach(currentContent.TwitterAccountName.Split(commaSeperatorChars), item =>
                    {
                        if (item.IndexOf(Global.PipeSeperator, StringComparison.Ordinal) > 0)
                        {
                            var accountName = item.Split(pipeSeperatorChars)[0];
                            var consumerKey = item.Split(pipeSeperatorChars)[1];
                            var consumerSecret = item.Split(pipeSeperatorChars)[2];
                            var accessToken = item.Split(pipeSeperatorChars)[3];
                            var accessTokenSecret = item.Split(pipeSeperatorChars)[4];
                            var twitterTimeoutInSecs = CacheTimeOutInSec(item, pipeSeperatorChars);

                            List<TwitterFeedReadModel> twitts = _twitterFeedService.GetFeeds(new TwitterGetFeedInput
                            {
                                ConsumerKey = consumerKey,
                                ConsumerSecret = consumerSecret,
                                AccessToken = accessToken,
                                AccessTokenSecret = accessTokenSecret,
                                TwitterTimeoutInSecs = twitterTimeoutInSecs,
                            });

                            twitts?.ForEach(tweetItem => allTweetResults.Add(
                                new TweetInfo
                                {
                                    TwitterString = tweetItem.Text.ConvertUrlsToLinks(),
                                    ScreenName = tweetItem.ScreenName,
                                    AccountName = accountName,
                                    Url = tweetItem.Source,
                                    CreatedAt = tweetItem.CreatedAt
                                }));
                        }
                    });
                    tweetResults =
                        allTweetResults.OrderByDescending(tweet => tweet.CreatedAt)
                            .Take(currentContent.TwitterMaxItems)
                            .ToList();
                }
            }

            #endregion

            return new Tuple<List<FacebookPostInfo>, List<TweetInfo>>(facebookResults, tweetResults);
        }

        private List<FeedItem> GetAllSocialMediaFeedItems(SocialMediaFeedsBlock currentContent,
            Tuple<List<FacebookPostInfo>, List<TweetInfo>> tuple)
        {
            if (tuple != null)
            {

                var tweetCount = currentContent.TwitterMaxItems > tuple.Item2.Count
                    ? tuple.Item2.Count
                    : currentContent.TwitterMaxItems;

                var allSocialMediaFeeds = new List<FeedItem>();

                foreach (var item in tuple.Item2.Take(tweetCount))
                {
                    allSocialMediaFeeds.Add(new FeedItem { TweetPost = item, PostedDate = item.CreatedAt });
                }

                return allSocialMediaFeeds.OrderByDescending(feed => feed.PostedDate).ToList();
            }

            return new List<FeedItem>();
        }

        private static double CacheTimeOutInSec(string item, char[] pipeSeperatorChars)
        {
            double cacheTimeOutInSec = double.TryParse(item.Split(pipeSeperatorChars).LastOrDefault(),
                out cacheTimeOutInSec)
                ? cacheTimeOutInSec
                : 600;
            return cacheTimeOutInSec;
        }

        #endregion
    }
}