using EPiServer.Data;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Dds.SocialMedia;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using Ericsson.Core.Business;
using Ericsson.Core.Services.Implementations.Caching;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// This class provide helper methods for social media accounts configured in admin mode.
    /// </summary>
    public static class SocialMediaHelper
    {
        private static IWebsiteCache WebsiteCache => ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();

        private static IWebsiteLogger WebsiteLogger => ServiceLocator.Current.GetInstance<IWebsiteLogger>();

        private static IBaseDdsService<YoutubeConfig> YoutubeConfigService => ServiceLocator.Current.GetInstance<IBaseDdsService<YoutubeConfig>>();

        private static IBaseDdsService<TwitterConfig> TwitterConfigService => ServiceLocator.Current.GetInstance<IBaseDdsService<TwitterConfig>>();

        /// <summary>
        /// Gets the youtube link from the text id (EPiServer.Data.Identity) of youtube config record.
        /// </summary>
        /// <param name="youtubeId">The youtube identifier.</param>
        /// <returns></returns>
        public static LinkItem GetYoutubeLink(string youtubeId)
        {
            var youtubeLink = new LinkItem { Text = "Youtube", Href = "https://www.youtube.com/user/" };
            var cacheKey = $"YoutubeConfigCache_{youtubeId}";
            try
            {
                if (!(WebsiteCache.Get(cacheKey) is YoutubeConfig youtubeAccount))
                {
                    // It is necessary to convert '_' (underscore) to ':' (colon) before trying to parse the Id
                    youtubeAccount = YoutubeConfigService.Get(Identity.Parse(youtubeId.Replace('_', ':')).ExternalId);
                    WebsiteCache.Insert(cacheKey, youtubeAccount, WebsiteCache.GetCacheEvictionPolicy());
                }

                youtubeLink.Href = $"{youtubeLink.Href}{youtubeAccount?.Handle}";
            }
            catch (Exception ex)
            {
                WebsiteLogger.Error(ex);
            }
            return youtubeLink;
        }

        /// <summary>
        /// Gets the twitter link from the text id (EPiServer.Data.Identity) of twitter config record.
        /// </summary>
        /// <param name="twitterId">The twitter identifier.</param>
        /// <returns></returns>
        public static LinkItem GetTwitterLink(string twitterId)
        {
            var twitterLink = new LinkItem { Text = "Twitter", Href = "https://twitter.com/" };
            var cacheKey = $"TwitterConfigCache_{twitterId}";
            try
            {
                if (!(WebsiteCache.Get(cacheKey) is TwitterConfig twitterAccount))
                {
                    // It is necessary to convert '_' (underscore) to ':' (colon) before trying to parse the Id
                    twitterAccount = TwitterConfigService.Get(Identity.Parse(twitterId.Replace('_', ':')).ExternalId);
                    WebsiteCache.Insert(cacheKey, twitterAccount, WebsiteCache.GetCacheEvictionPolicy());
                }
                twitterLink.Href = $"{twitterLink.Href}{twitterAccount?.ScreenName}";
            }
            catch (Exception ex)
            {
                WebsiteLogger.Error(ex);
            }

            return twitterLink;
        }

        public static LinkItem GetSocialMediaLinkItem(string socialLink, SocialType socialType)
        {
            if (string.IsNullOrWhiteSpace(socialLink))
            {
                return null;
            }

            return new LinkItem()
            {
                Href = socialLink,
                Text = GetSocialMediaText(socialType)
            };
        }

        private static string GetSocialMediaText(SocialType socialType)
        {
            return socialType switch
            {
                SocialType.Facebook => "Facebook",
                SocialType.Twitter => "X",
                SocialType.LinkedIn => "LinkedIn",
                _ => string.Empty
            };
        }
    }
}
