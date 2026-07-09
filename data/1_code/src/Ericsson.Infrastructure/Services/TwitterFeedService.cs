using EPiServer.Framework.Cache;
using Ericsson.Core;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.TwitterFeedServices;
using LinqToTwitter;
using LinqToTwitter.OAuth;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Infrastructure.Services
{
    /// <summary>
    /// Get new update from Ericsson's Twitter (now X) feed
    /// </summary>
    public class TwitterFeedService : ITwitterFeedService
    {
        private IWebsiteCache _websiteCache;
        private IWebsiteLogger _websiteLogger;

        public TwitterFeedService(ICachingProviderFactory cachingProviderFactory, IWebsiteLogger websiteLogger)
        {
            _websiteCache = cachingProviderFactory.Create();
            _websiteLogger = websiteLogger;
        }

        public List<TwitterFeedReadModel> GetFeeds(TwitterGetFeedInput input)
        {
            var auth = new SingleUserAuthorizer
            {
                CredentialStore = new InMemoryCredentialStore
                {
                    ConsumerKey = input.ConsumerKey,
                    ConsumerSecret = input.ConsumerSecret,
                    OAuthToken = input.AccessToken,
                    OAuthTokenSecret = input.AccessTokenSecret
                }
            };
            var twitterCtx = new TwitterContext(auth);
            var ownTweets = new List<Status>();
            try
            {
                // reduce network calls to facebook graph api by caching the data
                var cacheKey = $"Twitter-{nameof(GetFeeds)}-{input.ConsumerKey}-{input.AccessToken}";
                var twitterGlobalCacheKey = $"Global-Twitter-{nameof(GetFeeds)}-{input.ConsumerKey}-{input.AccessToken}";
                if (_websiteCache.Get(cacheKey) == null)
                {
                    var statusResponse = (from tweet in twitterCtx.Status
                                          where tweet.Type == StatusType.User
                                                && tweet.Count == Global.TwitterMaxRangeItems && tweet.IncludeRetweets == false
                                          select tweet).ToList();

                    if (statusResponse.Count > 0)
                        ownTweets.AddRange(statusResponse);


                    if (ownTweets.Count > 0)
                    {
                        _websiteCache.Insert(cacheKey, ownTweets,
                            _websiteCache.GetCacheEvictionPolicy(TimeSpan.FromSeconds(input.TwitterTimeoutInSecs), CacheTimeoutType.Absolute));

                        // Global cache does not expire
                        _websiteCache.Insert(twitterGlobalCacheKey, ownTweets, CacheEvictionPolicy.Empty);
                    }
                    else
                    {
                        ownTweets = _websiteCache.Get(twitterGlobalCacheKey) as List<Status>;
                    }
                }

                else
                {
                    ownTweets = _websiteCache.Get(cacheKey) as List<Status>;
                }
            }
            catch (Exception ex)
            {
                _websiteLogger.Error(ex, "Cannot retrieve Twitter feed");
            }

            return ownTweets?.Select(s => new TwitterFeedReadModel
            {
                CreatedAt = s.CreatedAt,
                ScreenName = s.ScreenName,
                Source = s.Source,
                Text = s.Text
            }).ToList();
        }
    }
}
