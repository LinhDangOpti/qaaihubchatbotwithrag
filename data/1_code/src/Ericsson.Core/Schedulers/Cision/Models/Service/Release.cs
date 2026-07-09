using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Ericsson.Core.Schedulers.Cision.Variables;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    [XmlRoot(ElementName = "Release")]
    public class Release
    {
        #region Attributes
        [XmlAttribute(AttributeName = "Id")]
        public string Id { get; set; }

        [XmlAttribute(AttributeName = "InformationType")]
        public string InformationType { get; set; }

        [XmlAttribute(AttributeName = "PublishDateUtc")]
        public string PublishDateUtc { get; set; }

        [XmlAttribute(AttributeName = "LastChangeDateUtc")]
        public string LastChangeDateUtc { get; set; }

        [XmlAttribute(AttributeName = "LanguageCode")]
        public string LanguageCode { get; set; }

        [XmlAttribute(AttributeName = "CountryCode")]
        public string CountryCode { get; set; }

        [XmlAttribute(AttributeName = "DetailUrl")]
        public string DetailUrl { get; set; }

        [XmlAttribute(AttributeName = "CisionWireUrl")]
        public string CisionWireUrl { get; set; }

        [XmlAttribute(AttributeName = "LogoUrl")]
        public string LogoUrl { get; set; }

        [XmlAttribute(AttributeName = "SourceId")]
        public string SourceId { get; set; }

        [XmlAttribute(AttributeName = "RawHtmlUrl")]
        public string RawHtmlUrl { get; set; }

        [XmlAttribute(AttributeName = "CanonicalUrl")]
        public string CanonicalUrl { get; set; }

        #endregion

        #region Elements
        [XmlElement(ElementName = "SyndicatedUrl")]
        public string SyndicatedUrl { get; set; }

        [XmlElement(ElementName = "SourceName")]
        public string SourceName { get; set; }

        [XmlElement(ElementName = "SeOrganizationNumber")]
        public string SeOrganizationNumber { get; set; }

        [XmlElement(ElementName = "SourceIsListed")]
        public string SourceIsListed { get; set; }

        [XmlElement(ElementName = "IptcCode")]
        public string IptcCode { get; set; }

        [XmlElement(ElementName = "CustomerReference")]
        public string CustomerReference { get; set; }

        [XmlElement(ElementName = "Title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "Header")]
        public string Header { get; set; }

        [XmlElement(ElementName = "Intro")]
        public string Intro { get; set; }

        [XmlElement(ElementName = "CompanyInformation")]
        public string CompanyInformation { get; set; }

        [XmlElement(ElementName = "Complete")]
        public string Complete { get; set; }

        [XmlElement(ElementName = "Contact")]
        public string Contact { get; set; }

        [XmlElement(ElementName = "HtmlTitle")]
        public string HtmlTitle { get; set; }

        [XmlElement(ElementName = "HtmlIntro")]
        public string HtmlIntro { get; set; }

        [XmlElement(ElementName = "HtmlHeader")]
        public string HtmlHeader { get; set; }

        [XmlElement(ElementName = "HtmlBody")]
        public string HtmlBody { get; set; }

        [XmlElement(ElementName = "HtmlContact")]
        public string HtmlContact { get; set; }

        [XmlElement(ElementName = "HtmlCompanyInformation")]
        public string HtmlCompanyInformation { get; set; }
        [XmlElement(ElementName = "LanguageVersions")]
        public LanguageVersions LanguageVersions { get; set; }

        [XmlElement(ElementName = "Categories")]
        public Categories Categories { get; set; }

        [XmlElement(ElementName = "Keywords")]
        public Keywords Keywords { get; set; }

        [XmlArray(ElementName = "Images")]
        public List<Image> Images { get; set; } 

        [XmlArray(ElementName = "Videos", IsNullable = true)]
        public List<Video> Videos { get; set; }

        [XmlArray(ElementName = "Files")]
        public List<File> Files { get; set; }

        [XmlArray(ElementName = "Quotes")]
        public List<Quote> Quotes { get; set; }

        [XmlArray(ElementName = "QuickFacts")]
        public List<QuickFact> QuickFacts { get; set; }

        [XmlArray(ElementName = "ExternalLinks")]
        public List<ExternalLink> ExternalLinks { get; set; }

        [XmlElement(ElementName = "SocialMediaPitch")]
        public string SocialMediaPitch { get; set; }

        [XmlArray(ElementName = "EmbeddedItems")]
        public List<EmbeddedItem> EmbeddedItems { get; set; }

        [XmlElement(ElementName = "IsRegulatory")]
        public string IsRegulatory { get; set; }
        #endregion

        [XmlIgnore]
        public IEnumerable<Document> Documents
        {
            get
            {
                return Files.Where(w => !w.ImageFile).Select(s => new Document
                {
                    LinkText = s.Title,
                    Description = s.Description,
                    FileName = s.FileName,
                    URL = s.Url,
                    Type = string.Equals(s.IsMain,"true", StringComparison.InvariantCultureIgnoreCase) ? FileType.Main : FileType.Attachment,
                    CreatedDateUtc = s.CreateDateUtc
                });
            }
        }
    }
}