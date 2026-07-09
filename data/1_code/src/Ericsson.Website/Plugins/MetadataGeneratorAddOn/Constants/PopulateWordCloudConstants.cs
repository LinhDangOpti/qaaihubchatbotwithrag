using Ericsson.Core.Models.Pages;
using System;
using System.Collections.Generic;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants
{
    public class PopulateWordCloudConstants
    {
        public const int MaxGetRelatedLevel = 5;

        public static readonly IList<Type> AllowTypes = new List<Type>()
        {
            typeof(ArticlePage), typeof(BlogPostPage), typeof(ContributorPage),
            typeof(EventPage), typeof(NewsItemPage),typeof(EtrReportPage),
            
            typeof(PodcastPage), typeof(PressReleasePage), typeof(SectionStartPage),
            typeof(StartPage), typeof(VideoPage), typeof(ProductPage), typeof(StorytellingPage)
        };

        public const int RequestGstMaxLength = 100000;
        public const int MaxJobToFetchHtml = 5;
        public const int MaxPageToFetchFromCMS = 200;

        public const string ContextCacheKey = "PageSaveDB:PageSaved";

        public static readonly List<string> IgnoreNodes = new()
        {
            "//script", "//link", "//style", "//noscript", "//header", "//footer", "//*[@class='data-hotspot']",
            "//*[@class='blog-tags']"
        };

        public static readonly List<string> SelectNodes = new()
        {
            "//*[@class='hero-container']", "//div[@id='primarycontent']"
        };
    }
}