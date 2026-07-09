using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using EPiServer;
using EPiServer.Core;
using EPiServer.Web.Routing;
using EPiServer.Web;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.StructuredData;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Services.Interfaces.Configuration;
using System.Globalization;
using EPiServer.DataAbstraction;
using Ericsson.Core.WebApi.Models.Kaltura;
using Newtonsoft.Json;

namespace Ericsson.Core.Business.StructuredData;

/// <summary>
/// Used as a service to work with a list data page
/// </summary>
public class StructuredDataManager : IStructuredDataManager
{
    private readonly ContentLocator _contentLocator;
    private readonly IUrlResolver _urlResolver;
    private readonly ISettingRepository _settingRepository;
    private readonly CultureInfo _cultureInfo = new("en-US");
    private readonly IContentTypeRepository _contentTypeRepository;

    public StructuredDataManager(ContentLocator contentLocator,
        IUrlResolver urlResolver,
        ISettingRepository settingRepository, 
        IContentTypeRepository contentTypeRepository)
    {
        _contentLocator = contentLocator;
        _urlResolver = urlResolver;
        _settingRepository = settingRepository;
        _contentTypeRepository = contentTypeRepository;
    }

    public string GetArticle(PublicContentPage currentPage)
    {
        SchemaArticle article = new SchemaArticle(GetSchemaType(currentPage))
        {
            Headline = currentPage.GetPageListingHeading(),
            Image = GetImage(currentPage),
            DatePublished = DateTimeHelpers.GetDatePublishedWithSpecificDatetimeFormat(currentPage, Global.DateTimeFormats.MetaDataDateTimeFormat, _cultureInfo),
            DateModified = DateTimeHelpers.GetDateModifiedWithSpecificDatetimeFormat(currentPage, Global.DateTimeFormats.MetaDataDateTimeFormat, _cultureInfo),
            Author = GetAuthors(currentPage),
            Publisher = GetPublisher(),
            Description = StringHelpers.StripHTML(GetDescription(currentPage)),
            ArticleBody = currentPage.MainBody != null ? StringHelpers.StripHTML(currentPage.MainBody.ToString()) : "",
        };

        return article.ToString();
    }
    /// <summary>
    /// Get Schema.org and display in homepage
    /// </summary>
    /// <returns>Schema organization</returns>
    public string GetOrganization()
    {
        var siteSettings = _settingRepository.SiteSettings;
        if (siteSettings == null) return string.Empty;

        if (string.IsNullOrEmpty(siteSettings.SchemaName) &&
            ContentReference.IsNullOrEmpty(siteSettings.SchemaLogo) &&
            siteSettings.SchemaSameAs == null &&
            string.IsNullOrEmpty(siteSettings.SchemaUrl))
            return null;

        var leftUrl = _settingRepository.CurrentSite.SiteUrl.ToString();

        var organization = new SchemaOrganization
        {
            Name = siteSettings.SchemaName,
            Logo = !ContentReference.IsNullOrEmpty(siteSettings.SchemaLogo) ? $"{leftUrl.TrimEnd(new[] { '/' })}{_urlResolver.GetUrl(siteSettings.SchemaLogo)}" : null,
            SameAs = siteSettings.SchemaSameAs?.ToList(),
            Url = siteSettings.SchemaUrl
        };

        return organization.ToString();
    }

    public string GetBreadcrumb(PublicContentPage currentPage)
    {
        var breadcrumbLinks = ViewModelHelpers.GetBreadcrumbLinks(currentPage).ToList();

        if (breadcrumbLinks.Any())
        {
            //rename the very first item name to "Home" as requirement
            breadcrumbLinks.First().Title = Global.StructuredDataConstants.BreadcrumbHome;

            var breadcrumbList = new SchemaBreadcrumbList
            {
                ItemListElement = new List<SchemaItemListElement>()
            };

            var position = 1;

            foreach (var link in breadcrumbLinks)
            {
                breadcrumbList.ItemListElement.Add(new SchemaItemListElement
                {
                    Position = position,
                    Name = link.Title,
                    Item = link.TargetContent.GetFriendlyUrl().BuildAbsoluteUrl()
                });

                position++;
            }

            return breadcrumbList.ToString();
        }

        return null;
    }

    public string GetPodcast(PodcastPage currentPage)
    {
        var podcastEpisode = new SchemaPodcastEpisode
        {
            Url = currentPage.GetFriendlyUrl().BuildAbsoluteUrl(),
            Name = currentPage.GetPageListingHeading(),
            DatePublished = DateTimeHelpers.GetDatePublishedWithSpecificDatetimeFormat(currentPage, Global.DateTimeFormats.MetaDataDateTimeFormat, _cultureInfo),
            DateModified = DateTimeHelpers.GetDateModifiedWithSpecificDatetimeFormat(currentPage, Global.DateTimeFormats.MetaDataDateTimeFormat, _cultureInfo),
            Description = currentPage.Preamble,
            TimeRequired = currentPage.AudioDuration > 0 ? XmlConvert.ToString(new TimeSpan(0, 0, currentPage.AudioDuration)) : null,
            AssociatedMedia = new SchemaMedia
            {
                ContentUrl = currentPage.GetAudioUrl()
            },
            PartOfSeries = new SchemaWorkSeries
            {
                Name = currentPage.GetSeries()?.GetPageListingHeading(),
                Url = currentPage.GetSeries()?.GetFriendlyUrl().BuildAbsoluteUrl()
            }
        };

        return podcastEpisode.ToString();
    }

    public string GetFaq(PublicContentPage currentPage)
    {
        var faqBlocks = currentPage.GetBlocks<MicrodataFaqBlock>();

        //Page only has 01 Microdata FAQ blog
        if (faqBlocks.Count == 1)
        {
            var schemaFaq = new SchemaFAQ();

            foreach (var item in faqBlocks.First().FaqItems)
            {
                schemaFaq.MainEntity.Add(new FAQMainEntity
                {
                    Name = item.Headline,
                    AcceptedAnswer = new FAQAnswer
                    {
                        Text = item.MainBody.ConvertFriendlyUrlInXhtmlString()
                    }
                });
            }

            return schemaFaq.ToString();
        }

        return null;
    }

    public string GetEvent(EventPage currentPage)
    {
        var schemaEvent = new SchemaEvent
        {
            Name = currentPage.GetPageListingHeading(),
            StartDate = DateTimeHelpers.ConvertToUtcDateTime(currentPage.ConvertedEventStartTime, currentPage.TimeZone).ToString(CultureInfo.InvariantCulture),
            EndDate = DateTimeHelpers.ConvertToUtcDateTime(currentPage.ConvertedEventEndTime, currentPage.TimeZone).ToString(CultureInfo.InvariantCulture),
            Description = !string.IsNullOrEmpty(currentPage.Preamble) ? currentPage.Preamble : currentPage.MetaDescription,
            EventStatus = nameof(SchemaEventStatus.EventScheduled),
            Image = GetImage(currentPage),
            Organizer = GetPublisher(),
            EventAttendanceMode = currentPage.IsWebinar ? nameof(EventAttendanceMode.Online) : nameof(EventAttendanceMode.Offline),
        };

        // Get location details in EventLocation. Split by comma and take the first part as street address.
        // In case multiple lines are provided, only the first line is used.
        var location = string.Empty;
        var address = string.Empty;
        if (!string.IsNullOrEmpty(currentPage.EventLocation))
        {
            if(currentPage.EventLocation.Contains("\n"))
            {
                var indexOfFirstLineBreak = currentPage.EventLocation.IndexOf("\n", StringComparison.Ordinal);
                
                location = currentPage.EventLocation
                    .Substring(0, indexOfFirstLineBreak)
                    .Trim();
                
                address = currentPage.EventLocation
                    .Substring(indexOfFirstLineBreak + 1)
                    .Replace("\n", "")
                    .Trim();
            }
            if ((string.IsNullOrEmpty(location) || string.IsNullOrEmpty(address)) 
                && currentPage.EventLocation.Contains(","))
            {
                var indexOfFirstComma = currentPage.EventLocation.IndexOf(",", StringComparison.Ordinal);
                
                location = currentPage.EventLocation
                    .Substring(0, indexOfFirstComma)
                    .Trim();
                
                address = currentPage.EventLocation
                    .Substring(indexOfFirstComma + 1)
                    .Trim();
            }
            if (string.IsNullOrEmpty(location) || string.IsNullOrEmpty(address))
            {
                location = address = currentPage.EventLocation;
            }
        }
        
        if (!currentPage.IsWebinar)
        {
            schemaEvent.Location = new SchemaEventLocation
            {
                Name = location,
                Address = new PostalAddress
                {
                    StreetAddress = address
                }
            };
        }
        
        return schemaEvent.ToString();
    }

    #region Private Methods

    private string GetSchemaType(PublicContentPage currentPage)
    {
        switch (currentPage)
        {
            case BlogPostPage:
                return "BlogPosting";
            case PressReleasePage:
            case NewsItemPage:
                return "NewsArticle";
            default:
                return "";
        }
    }

    private List<SchemaAuthor> GetAuthors(PublicContentPage currentPage)
    {
        List<SchemaAuthor> authors = new List<SchemaAuthor>();


        if (currentPage is AuthorRelatedPage authorRelatedPage)
        {
            if (authorRelatedPage.ContributorTags != null)
            {
                var contributorPages = _contentLocator.GetPages<ContributorPage>(authorRelatedPage.ContributorTags);

                foreach (var page in contributorPages)
                {
                    authors.Add(new SchemaAuthor
                    {
                        Type = Global.StructuredDataConstants.Person,
                        Name = !string.IsNullOrWhiteSpace(page.Heading) ? page.Heading : page.Name,
                        Url = _urlResolver.GetUrl(page.ContentLink, page.Language.Name, new UrlResolverArguments { ContextMode = ContextMode.Default }).BuildAbsoluteUrl()
                    });
                }
            }
        }
        else
        {
            authors.Add(new SchemaAuthor
            {
                Type = Global.StructuredDataConstants.Organization,
                Name = Global.StructuredDataConstants.Ericsson
            });
        }
        return authors;
    }

    private SchemaPublisher GetPublisher()
    {
        var publisher = new SchemaPublisher
        {
            Logo =
            {
                Url = new Url(Global.OpenGraphImagePath).ToString().BuildAbsoluteUrl()
            }
        };

        return publisher;
    }

    private string GetDescription(PublicContentPage currentPage)
    {
        var description = currentPage.Preamble;

        currentPage.Preamble = currentPage switch
        {
            NewsItemBasePage newsItemBasePage => newsItemBasePage.PreambleHtml is { IsEmpty: false }
                ? newsItemBasePage.PreambleHtml.ToString()
                : string.Empty,
            BlogPostPage blogPostPage => blogPostPage.PreambleHtml is { IsEmpty: false }
                ? blogPostPage.PreambleHtml.ToString()
                : string.Empty,
            _ => currentPage.Preamble
        };

        return description;
    }

    private List<string> GetImage(PublicContentPage currentPage)
    {
        List<string> images = new List<string>();

        ResponsiveImageData responsiveImageData = null;

        // Get page's image markup
        ExtendedImageReference imageRef = currentPage.GetListingImageWithFallback();

        if (imageRef != null)
        {
            responsiveImageData = imageRef.ContentLink.GetResponsiveImageData(Global.ResponsiveImageTypes.ListPage, null, null, imageRef.AltText, null, null);
        }

        if (responsiveImageData != null)
        {
            images.Add(responsiveImageData.Path.BuildAbsoluteUrl());
        }

        return images;
    }

    #endregion
}