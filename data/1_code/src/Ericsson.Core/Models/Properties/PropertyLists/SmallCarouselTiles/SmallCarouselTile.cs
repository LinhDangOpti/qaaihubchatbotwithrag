using System;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;

namespace Ericsson.Core.Models.Properties.PropertyLists.SmallCarouselTiles;

public class SmallCarouselTile : IHasFallbackImageAltText
{
    [Display(Name = "/contenttypes/CarouselTile/properties/Heading/caption")]
    public virtual string Heading { get; set; }

    [UIHint(UIHint.Textarea)]
    [Display(Name = "/contenttypes/CarouselTile/properties/Text/caption")]
    public virtual string Text { get; set; }

    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    [UISetting(false)]
    [Display(Name = "/contenttypes/CarouselTile/properties/Image/caption")]
    public virtual ContentReference Image { get; set; }

    [StringLength(250)]
    [Display(Name = "/contenttypes/CarouselTile/properties/ImageAltText/caption")]
    [UIHint("LargeTextBox")]
    public virtual string ImageAltText { get; set; }

    [ScaffoldColumn(false)]
    public virtual DateTime? Date { get; set; }

    [ScaffoldColumn(false)]
    public virtual string ContentType { get; set; }

    [JsonConverter(typeof(UrlConverter))]
    [UIHint(CustomUrlPropertyAutoMapExternalContent.UrlPropertyAutoMapExternalContentHint)]
    [Required]
    public virtual Url Link { get; set; }

    public virtual string OverrideContentType { get; set; }

    public bool NeedsFallbackAltText()
    {
        return string.IsNullOrWhiteSpace(ImageAltText);
    }

    public ContentReference GetImageNeedsAltTextReference()
    {
        return Image;
    }

    public void SetFallbackImageAltText(string altText)
    {
        if (NeedsFallbackAltText())
        {
            ImageAltText = altText;
        }
    }

    public void PopulateDataForTile()
    {
        if (Link == null || Link.IsEmpty())
        {
            return;
        }

        var urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();
        var content = urlResolver.Route(new UrlBuilder(Link.Path));
        if (content != null)
        {
            Date = PopulateDateTime(content);
            ContentType = PopulateContentType(content);
        }
    }

    private DateTime? PopulateDateTime(IContent content)
    {
        if (content is EventPage eventPage)
        {
            if (string.IsNullOrEmpty(eventPage.EventStartTime))
            {
                return null;
            }

            var eventTime = DateTime.Parse(eventPage.EventStartTime);
            return eventTime;
        }

        if (content is BlogPostPage or NewsItemBasePage)
        {
            return content.GetStartPublish();
        }

        return content is PageData versionable ? versionable.Changed : null;
    }

    private string PopulateContentType(IContent content)
    {
        if (content is PublicContentPage publicContentPage && publicContentPage.ContentTypeTag != null)
        {
            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
            var contentType = contentLoader.Get<TagPage>(publicContentPage.ContentTypeTag);
            return contentType.Name;
        }

        return string.Empty;
    }
}