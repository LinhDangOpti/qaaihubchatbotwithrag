#nullable enable
using System;
using System.Collections.Generic;
using EPiServer.Core;
using Newtonsoft.Json;

namespace Ericsson.Website.WebApi.Models.Entities
{
    /// <summary>
    /// Web API model for public content page
    /// </summary>
    public class PublicContentModel : ApiContentModel
    {
        public int Id { get; set; }
        public string? Language { get; set; }

        /// <summary>
        /// Gets or sets the published date.
        /// </summary>
        public DateTime PublishedDate { get; set; }

        /// <summary>
        /// Gets or sets the published date string.
        /// </summary>
        public string? PublishedDateString { get; set; }

        /// <summary>
        /// Gets or sets the headline.
        /// </summary>
        public string? Headline { get; set; }

        /// <summary>
        /// Gets or sets the preamble.
        /// </summary>
        public string? Preamble { get; set; }

        public string MetaDescription { get; set; }
        
        /// <summary>
        /// Gets or sets the hashtags.
        /// </summary>
        public string? HashTags { get; set; }

        /// <summary>
        /// Concatination string of Category Tag name
        /// </summary>
        public string? Categories { get; set; }

        /// <summary>
        /// The string from the defined ContentType's name
        /// </summary>
        public string? ContentTypeName { get; set; }

        /// <summary>
        /// Gets or sets the content tag (eg News, Press release).
        /// </summary>
        /// <value>
        /// The content tag.
        /// </value>
        public string? ContentTag { get; set; }

        /// <summary>
        /// Gets or sets the content tag id (eg News, Press release).
        /// </summary>
        /// <value>
        /// The content tag id.
        /// </value>
        public int ContentTagId { get; set; }

        /// <summary>
        /// Concatination string of Internal Tag name
        /// </summary>
        public string? InternalTags { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is a press release.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is a press release; otherwise, <c>false</c>.
        /// </value>
        public bool IsPressRelease { get; set; }

        /// <summary>
        /// Gets or sets the press release content tag (General press release or Regulatory release).
        /// This field is only used on Latest News Page
        /// </summary>
        /// <value>
        /// The press release content tag.
        /// </value>
        public string? PressReleaseContentTag { get; set; }

        /// <summary>
        /// The resolved Url from the source page
        /// </summary>
        public string? Url { get; set; }

        /// <summary>
        /// Gets and sets the category
        /// </summary>
        public IList<TagModel> ListCategory { get; set; } = new List<TagModel>();

        /// <summary>
        /// Gets and sets the hashtags
        /// </summary>
        public IList<TagModel> ListHashTag { get; set; } = new List<TagModel>();

        /// <summary>
        /// Gets or sets the list image markup (HTML).
        /// </summary>
        /// <value>
        /// The list image markup.
        /// </value>
        public string? ListImageMarkup { get; set; }

        [Obsolete("This property seems to be useless because the whole <img> is built in ListImageMarkup already.")]
        public string? ImageAltText { get; set; }

        /// <summary>
        /// Gets or sets the list heading.
        /// </summary>
        public string? ListHeading { get; set; }

        /// <summary>
        /// Gets or sets the separated contributor names
        /// </summary>
        public string? Author { get; set; }

        /// <summary>
        /// Gets or sets the list of contributor.
        /// </summary>
        public ICollection<TagModel> ListContributor { get; set; } = Array.Empty<TagModel>();

        /// <summary>
        /// Gets or sets a value indicating whether this page is available in other languages.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this page is available in other languages; otherwise, <c>false</c>.
        /// </value>
        public bool AvailableInOtherLanguages { get; set; }

        /// <summary>
        /// Gets or sets the other available languages. The Tuple item provide language name & link to current page in that language.
        /// </summary>
        /// <value>
        /// The other available languages.
        /// </value>
        public List<Tuple<string, string>> OtherLanguages { get; set; } = new List<Tuple<string, string>>();

        public List<string> VisibleToMarket { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets AutomaticReadTimeEstimate.
        /// </summary>
        /// <value>
        /// Calculate ReadTime base on number of words in MainBody section (the calculation happen on saving item).
        /// </value>
        public int AutomaticReadTimeEstimate { get; set; }

        public string? PodcastSeriesName { get; set; }

        public string? PodcastEpisode { get; set; }
        
        [JsonIgnore]
        public IContent Content { get; set; }

        public bool CanShowPreamble { get; set; }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="PublicContentModel"/> class.
        /// </summary>
        public PublicContentModel()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicContentModel"/> class base on an existing model.
        /// </summary>
        /// <param name="cloningModel">The cloning model.</param>
        public PublicContentModel(PublicContentModel cloningModel)
        {
            Id = cloningModel.Id;
            Language = cloningModel.Language;
            Author = cloningModel.Author;
            AutomaticReadTimeEstimate = cloningModel.AutomaticReadTimeEstimate;
            ListContributor = cloningModel.ListContributor;
            AvailableInOtherLanguages = cloningModel.AvailableInOtherLanguages;
            Categories = cloningModel.Categories;
            ContentTag = cloningModel.ContentTag;
            ContentTagId = cloningModel.ContentTagId;
            InternalTags = cloningModel.InternalTags;
            ContentTypeName = cloningModel.ContentTypeName;
            HashTags = cloningModel.HashTags;
            Headline = cloningModel.Headline;
            IsPressRelease = cloningModel.IsPressRelease;
            ListCategory = cloningModel.ListCategory;
            ListHashTag = cloningModel.ListHashTag;
            ListHeading = cloningModel.ListHeading;
            ListImageMarkup = cloningModel.ListImageMarkup;
            ImageAltText = cloningModel.ImageAltText;
            OtherLanguages = cloningModel.OtherLanguages;
            Preamble = cloningModel.Preamble;
            PressReleaseContentTag = cloningModel.PressReleaseContentTag;
            PublishedDate = cloningModel.PublishedDate;
            PublishedDateString = cloningModel.PublishedDateString;
            Url = cloningModel.Url;
            PodcastSeriesName = cloningModel.PodcastSeriesName;
            PodcastEpisode = cloningModel.PodcastEpisode;
            VisibleToMarket = cloningModel.VisibleToMarket;
            Content = cloningModel.Content;
            CanShowPreamble = cloningModel.CanShowPreamble;
            MetaDescription = cloningModel.MetaDescription;
        }
    }
}