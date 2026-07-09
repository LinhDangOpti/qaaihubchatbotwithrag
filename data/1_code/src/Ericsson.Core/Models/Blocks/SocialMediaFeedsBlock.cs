using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Find.Cms;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Properties.SocialMediaSelectors;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Social media feeds", GUID = "FE3BEE2D-46D0-4651-9FB2-506B68998C95",
        Description = "Used for adding a feed from Ericsson's social media channels, Twitter, LinkedIn and Facebook.",
        Order = 40,
        GroupName = TypeGroupNames.Listing)]
    [SiteImageUrl(StaticGraphicsFolderPath + "social-media-feeds-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    [IndexInContentAreas]
    public class SocialMediaFeedsBlock : SiteBlockData
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 100)]
        public virtual string Headline { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Searchable(false)]
        [GroupingHeader("X")]
        [Display(Order = 110, Name = "Select X account")]
        [SelectMany(SelectionFactoryType = typeof(TwitterSelectionFactoryNew))]
        public virtual string TwitterAccountName { get; set; }

        [CultureSpecific]
        [Display(Order = 120, Name = "Maximum items to display")]
        [Range(0, TwitterMaxRangeItems)]
        public virtual int TwitterMaxItems { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Searchable(false)]
        [GroupingHeader("LinkedIn")]
        [Display(Order = 120, Name = " Select LinkedIn account")]
        [ScaffoldColumn(false)]
        public virtual string LinkedInAccountName { get; set; }

        [CultureSpecific]
        [Display(Order = 130, Name = "Maximum items to display")]
        [Range(0, LinkedinMaxRangeItems)]
        [ScaffoldColumn(false)]
        public virtual int LinkedInMaxItems { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Searchable(false)]
        [GroupingHeader("Facebook")]
        [ScaffoldColumn(false)]
        [Display(Order = 140, Name = "Select Facebook account")]
        public virtual string FacebookAccountName { get; set; }

        [CultureSpecific]
        [Display(Order = 150, Name = "Maximum items to display")]
        [Range(0, FacebookMaxRangeItems)]
        [ScaffoldColumn(false)]
        public virtual int FacebookMaxItems { get; set; }

        /// <summary>
        /// Return DisplayName for search data
        /// </summary>
        [Searchable]
        [ScaffoldColumn(false)]
        public virtual string FacebookDisplayName
        {
            get
            {
                return GetDisplayNames(this.GetPropertyValue("FacebookAccountName"), 3);
            }
        }

        /// <summary>
        /// Return DisplayName for search data
        /// </summary>
        [Searchable(false)]
        [ScaffoldColumn(false)]
        public virtual string LinkedInDisplayName
        {
            get
            {
                return GetDisplayNames(this.GetPropertyValue("LinkedInAccountName"), 1);
            }
        }

        /// <summary>
        /// Return DisplayName for search data
        /// </summary>
        [Searchable]
        public virtual string TwitterDisplayName
        {
            get
            {
                return GetDisplayNames(this.GetPropertyValue("TwitterAccountName"), 0);
            }
        }

        #region Private Methods

        private string GetDisplayNames(string accounts, int namePosition)
        {
            var accs = string.IsNullOrWhiteSpace(accounts) ? null :
                accounts.Split(new[] { CommaSeperator }, StringSplitOptions.RemoveEmptyEntries);

            if (accs == null || accs.Length < 1)
                return string.Empty;

            var names = accs.Select(s =>
            {
                var indices = SplitAccount(s);
                return indices != null && indices.Length > namePosition ?
                    indices[namePosition] : string.Empty;
            });

            return names.Count() > 0 ? string.Join(",", names) : string.Empty;
        }

        private string[] SplitAccount(string strAccount)
        {
            return string.IsNullOrWhiteSpace(strAccount) ? null :
                strAccount.Split(new[] { PipeSeperator }, StringSplitOptions.RemoveEmptyEntries);
        }

        #endregion
    }
}