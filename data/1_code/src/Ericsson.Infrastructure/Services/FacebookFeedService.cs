using EPiServer.Framework.Cache;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.FacebookFeedServices;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Models.SocialMedia;
using Facebook;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Services
{
    /// <summary>
    /// Get new update from Ericsson's Facebook feed
    /// </summary>
    public class FacebookFeedService : IFacebookFeedService
    {
        private IWebsiteCache _websiteCache;
        private IWebsiteLogger _websiteLogger;

        public FacebookFeedService(ICachingProviderFactory cachingProviderFactory, IWebsiteLogger websiteLogger)
        {
            _websiteCache = cachingProviderFactory.Create();
            _websiteLogger = websiteLogger;
        }

        public async Task<List<FacebookPostInfo>> GetPosts(FacebookGetPostsInput input)
        {
            var postsList = new List<FacebookPostInfo>();

            try
            {
                // reduce network calls to facebook graph api by caching the data
                var cacheKey = $"Facebook-{nameof(GetPosts)}-{input.AccountName}-{input.PageId}";
                var globalCacheKey = $"Global-Facebook-{nameof(GetPosts)}-{input.AccountName}-{input.PageId}";

                if (_websiteCache.Get(cacheKey) == null)
                {
                    var client = new FacebookClient(input.AccessToken);
                    var fields = new { fields = "name,posts", limit = 10 };
                    var result = await client.GetTaskAsync<FacebookFeedData>($"/{input.PageId}", fields);//?fields=name,posts&limit=10

                    if (result?.Posts.Data.Count > 0)
                    {
                        foreach (var post in result.Posts.Data)
                        {
                            postsList.Add(new FacebookPostInfo()
                            {
                                AccountName = input.AccountName,
                                PostId = post.Id,
                                PostStory = post.Story,
                                PostMessage = post.Message.ConvertUrlsToLinks(),
                                CreatedDateTime = post.CreatedTime,
                            });
                        }
                    }

                    //4800/24 = 200/hr = ~3.5/minute
                    if (postsList.Count > 0)
                    {
                        _websiteCache.Insert(cacheKey, postsList, _websiteCache.GetCacheEvictionPolicy(TimeSpan.FromSeconds(input.CacheTimeOutInSec), CacheTimeoutType.Absolute));

                        // Global cache does not expire
                        _websiteCache.Insert(globalCacheKey, postsList, CacheEvictionPolicy.Empty);
                    }
                    else
                    {
                        postsList = _websiteCache.Get(globalCacheKey) as List<FacebookPostInfo>;
                    }
                }
                else
                {
                    postsList = _websiteCache.Get(cacheKey) as List<FacebookPostInfo>;
                }
            }
            catch (Exception ex)
            {
                _websiteLogger.Error(ex, "Failed to get facebook posts");
            }

            return postsList;
        }
    }
}
