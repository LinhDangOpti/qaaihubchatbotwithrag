using EPiBootstrapArea;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(GUID = "c9423874-c6eb-43dd-9d65-1ef1fb555e9f", DisplayName = "Social media links",
        Description = "Display icon links to social media.",
        Order = 140,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "social-media-links-block.png")]
    [DefaultDisplayOption(ContentAreaTags.FullWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.FullWidth)]
    public class SocialMediaLinksBlock : SiteBlockData, IFullWidthBlock
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 200)]
        public virtual string SectionHeading { get; set; }


        [Display(Name = "Hide logo text", Description = "", GroupName = TabGroupNames.Content, Order = 250)]
        public virtual bool HideLogoText { get; set; }

        #region Twitter
        
        [CultureSpecific]
        [Display(Name = "Twitter link", GroupName = TabGroupNames.Content, Order = 300)]
        public virtual Url TwitterUrl { get; set; }

        #endregion

        #region LinkedIn
        
        [CultureSpecific]
        [Display(Name = "LinkedIn link", GroupName = TabGroupNames.Content, Order = 500)]
        public virtual Url LinkedInUrl { get; set; }

        #endregion

        #region Youtube
        
        [CultureSpecific]
        [Display(Name = "Youtube link", GroupName = TabGroupNames.Content, Order = 700)]
        public virtual Url YoutubeUrl { get; set; }

        #endregion

        #region Facebook
        
        [CultureSpecific]
        [Display(Name = "Facebook link", Description = "", GroupName = TabGroupNames.Content, Order = 900)]
        public virtual Url FacebookUrl { get; set; }

        #endregion

        #region Flickr
        
        [CultureSpecific]
        [Display(Name = "Flickr link", GroupName = TabGroupNames.Content, Order = 1100)]
        public virtual Url FlickrUrl { get; set; }

        #endregion

        #region Instagram
        
        [CultureSpecific]
        [Display(Name = "Instagram link", GroupName = TabGroupNames.Content, Order = 1300)]
        public virtual Url InstagramUrl { get; set; }

        #endregion

        #region WeChat
        
        [CultureSpecific]
        [Display(Name = "WeChat link", GroupName = TabGroupNames.Content, Order = 1500)]
        public virtual Url WeChat { get; set; }

        #endregion

        #region Weibo
        
        [CultureSpecific]
        [Display(Name = "Weibo link", GroupName = TabGroupNames.Content, Order = 1700)]
        public virtual Url Weibo { get; set; }

        #endregion

        #region Blog
        
        [CultureSpecific]
        [Display(Name = "Blog link", GroupName = TabGroupNames.Content, Order = 1900)]
        public virtual Url Blog { get; set; }

        #endregion

        #region ContactUs
        
        [CultureSpecific]
        [Display(Name = "Contact us link", Description = "", GroupName = TabGroupNames.Content, Order = 2100)]
        public virtual Url ContactUs { get; set; }

        #endregion

    }
}