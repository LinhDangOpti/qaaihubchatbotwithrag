using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Find.Cms;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using EnumsNET;
using EPiServer.DataAbstraction;
using Ericsson.Core.Business;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Search;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Schedulers.SiteMap.Helpers
{
    public class SitemapXmlGenerator : ISitemapXmlGenerator
    {
        /// <summary>
        /// The sitemap file name (in media library)
        /// </summary>
        public const string ExternalSitemapFileName = "Sitemap.xml";
        public const string InternalSitemapFileName = "Internal-Sitemap.xml";
        public const string MarketplaceSitemapFileName = "Marketplace-Sitemap.xml";
        public const string NewsSitemapFileName = "News-Sitemap.xml";

        /// <summary>
        /// The sitemap index file name (in media library)
        /// </summary>
        public const string ExternalSitemapIndexFileName = "Sitemap-index.xml";
        public const string InternalSitemapIndexFileName = "Internal-Sitemap-index.xml";
        public const string MarketplaceSitemapIndexFileName = "Marketplace-Sitemap-index.xml";
        public const string NewsSitemapIndexFileName = "News-Sitemap-index.xml";

        /// <summary>
        /// The site map file name format as generated in sitemap-index.xml file (if the site has multiple sitemap)
        /// </summary>
        public const string MultipleExternalSitemapNameFormat = "Sitemap-{0}.xml";
        public const string MultipleInternalSitemapNameFormat = "Internal-Sitemap-{0}.xml";
        public const string MultipleMarketplaceSitemapNameFormat = "Marketplace-Sitemap-{0}.xml";
        public const string MultipleNewsSitemapNameFormat = "News-Sitemap-{1}.xml";

        /// <summary>
        /// The multiple sitemap identifier format (for .ToString() method)
        /// </summary>
        public const string MultipleSitemapIdFormat = "00";

        /// <summary>
        /// The sitemap file extension (in media library)
        /// </summary>
        public const string SitemapFileExtension = "xml";

        /// <summary>
        /// The cache key to store content of sitemap.xml file in memory so we won't have to download it from blob storage everytime a request is made.
        /// </summary>
        public const string ExternalSitemapFileCacheKey = "SitemapXML.{0}";
        public const string InternalSitemapFileCacheKey = "Internal-SitemapXML.{0}";
        public const string MarketplaceSitemapFileCacheKey = "Marketplace-SitemapXML.{0}";
        public const string NewsSitemapFileCacheKey = "News-SitemapXML.{0}";

        /// <summary>
        /// The cache key to store content of sitemap-{id}.xml file (incase there are multiple sitemap files) in memory so we won't have to download it from blob storage everytime a request is made.
        /// </summary>
        public const string MultipleExternalSitemapFileCacheKey = "MultipleSitemapXML.{0}_{1}";
        public const string MultipleInternalSitemapFileCacheKey = "MultipleInternalSitemapXML.{0}_{1}";
        public const string MultipleMarketplaceSitemapFileCacheKey = "MultipleMarketplaceSitemapXML.{0}_{1}";
        public const string MultipleNewsSitemapFileCacheKey = "MultipleNewsSitemapXML.{0}_{1}";

        /// <summary>
        /// The cache key to store content of sitemap_index.xml file in memory so we won't have to generate it everytime a request is made.
        /// </summary>
        public const string ExternalSitemapIndexFileCacheKey = "SitemapIndexXML.{0}";
        public const string InternalSitemapIndexFileCacheKey = "InternalSitemapIndexXML.{0}";
        public const string MarketplaceSitemapIndexFileCacheKey = "MarketplaceSitemapIndexXML.{0}";
        public const string NewsSitemapIndexFileCacheKey = "NewsSitemapIndexXML.{0}";

        /// <summary>
        /// The sitemap file name regular expression. This expression allows detection of all xml files related to sitemap feature.
        /// </summary>
        public const string SitemapFileNameRegex = "^sitemap((-[0-9]{2,})*|-index).xml$";
        public const string InternalSitemapFileNameRegex = "^internal-sitemap((-[0-9]{2,})*|-index).xml$";
        public const string MarketplaceSitemapFileNameRegex = "^marketplace-sitemap((-[0-9]{2,})*|-index).xml$";
        public const string NewsSitemapFileNameRegex = "^news-sitemap((-[0-9]{2,})*|-index).xml$";

        public const string SitemapGeneratorCacheKey = "__SitemapGeneratorCacheKey__";
        
        /// <summary>
        /// The maximum number of entries in a single sitemap file.
        /// </summary>
        public const int SitemapMaxNumberOfEntries = 50000;

        private readonly IWebsiteLogger _logger;
        private readonly IFindHelper _findHelper;
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteCache _websiteCache;
        private readonly IUrlResolver _urlResolver;
        private readonly IContentTypeRepository _contentTypeRepository;

        /// <summary>
        /// The XMLNS defaul namespace for sitemap.xml & sitemap_index.xml files. This will be used for all XML elements in the files.
        /// </summary>
        private readonly XNamespace _xmlns = XNamespace.Get("http://www.sitemaps.org/schemas/sitemap/0.9");
        private readonly XNamespace _newsXNamespace = XNamespace.Get("http://www.google.com/schemas/sitemap-news/0.9");
        private readonly string rootNs = "http://www.sitemaps.org/schemas/sitemap/0.9";
        private readonly string newsNs = "http://www.google.com/schemas/sitemap-news/0.9";


        private List<Type> _listMarketplaceTypes =
        [
            typeof(MarketplaceProductPage),
            typeof(MarketplaceGenericListPage),
            typeof(CompanyPage)
        ];
        private List<int> _marketPlaceContentTypeIds;

        private List<int> MarketPlaceContentTypeIds => _marketPlaceContentTypeIds ??=
            _contentTypeRepository.List().Where(s => _listMarketplaceTypes.Contains(s.ModelType)).Select(s => s.ID)
                .ToList();
        private readonly CancellationTokenSource _cancellationTokenSource = new();
        private CancellationToken CancellationToken => _cancellationTokenSource.Token;
        /// <summary>
        /// Gets a value indicating whether to stop the generation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if [stop generation]; otherwise, <c>false</c>.
        /// </value>
        protected bool StopGeneration { get; private set; }

        public SitemapXmlGenerator(IWebsiteLogger logger, IFindHelper findHelper,
            IContentRepository contentRepository, ICachingProviderFactory cachingProviderFactory, IUrlResolver urlResolver, IContentTypeRepository contentTypeRepository)
        {
            _logger = logger;
            _findHelper = findHelper;
            _contentRepository = contentRepository;
            _websiteCache = cachingProviderFactory.Create();
            _urlResolver = urlResolver;
            _contentTypeRepository = contentTypeRepository;
        }

        /// <inheritdoc />
        public bool VerifySettings(SiteSettingsPage siteSettingsPage)
        {
            if (siteSettingsPage != null && (ContentReference.IsNullOrEmpty(siteSettingsPage.SitemapsContainer)
                                             || siteSettingsPage.SitemapsContainer == ContentReference.EmptyReference
                                             || !_contentRepository.TryGet(siteSettingsPage.SitemapsContainer, out ContentFolder _)))
            {
                return false;
            }
            return true;
        }

        /// <inheritdoc />
        public XDocument GenerateSitemapIndexXmlContent(SiteDefinition siteDefinition, int numberOfSitemapFiles)
        {
            var sitemapIndexElement = GetSitemapIndexElement();
            var document = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), sitemapIndexElement);

            // Add generated sitemap.xml files.
            for (var i = 0; i < numberOfSitemapFiles; i++)
            {
                var sitemapElement = new XElement(_xmlns + "sitemap");
                var loc = new XElement(GetLoc(siteDefinition.SiteUrl, string.Format(MultipleExternalSitemapNameFormat,
                    (i + 1).ToString(MultipleSitemapIdFormat))));
                sitemapElement.Add(loc);
                sitemapIndexElement.Add(sitemapElement);
            }

            return document;
        }


        /// <inheritdoc />
        public async Task<List<string>> GenerateSitemapForSingleSite(SiteDefinition siteDefinition,
            SiteSettingsPage siteSettingsPage)
        {
            var messages = new StringBuilder($"Generate sitemap for site {siteDefinition.Name} has errors");
            JobMessageScope.OnStatusChanged($"Starting generate site map for single site {siteDefinition.Name}");
            var publicContentPages = new List<SitemapPageDetail>();
            var getPageErrorMessage = await GetAllPagesForSite(siteSettingsPage, publicContentPages);

            if (!string.IsNullOrWhiteSpace(getPageErrorMessage))
            {
                messages.AppendLine($"<pre> - {getPageErrorMessage} </pre>");
                return [messages.ToString()];
            }

            var filterPages = publicContentPages.ToList();
            ThrowIfCancellationRequested();
            JobMessageScope.OnStatusChanged(
                $"Start generating site map information for site {siteDefinition.Name}");
            var sitemapDataInfos = GenerateSitemaps(siteDefinition, siteSettingsPage, filterPages);
            // Periodically check for stop signal
            ThrowIfCancellationRequested();
            var errors = sitemapDataInfos.Where(i => i.HasError).Select(i =>
            {
                
                foreach (var message in i.ErrorMessages)
                {
                    messages.AppendLine($"<pre> - {message} </pre>");
                }

                return messages.ToString();
            }).ToList();

            return errors;
        }

        /// <inheritdoc />
        public XDocument GenerateSitemapXmlContent(SiteDefinition siteDefinition,
            IEnumerable<SitemapPageDetail> publicContentPages)
        {
            var sitemapElement = GetUrlsetElement();
            var document = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), sitemapElement);

            // Add url for each page in sitemap
            foreach (var page in publicContentPages)
            {
                // Periodically check for stop signal
                ThrowIfCancellationRequested();

                var url = new XElement(_xmlns + "url");

                // Loc element
                var loc = new XElement(GetLoc(siteDefinition.SiteUrl, page.Url));
                url.Add(loc);
                sitemapElement.Add(url);
                
                // Last mod element
                if (page.Saved == DateTime.MinValue)
                {
                    continue;
                }
                var lastMod = GetLastMod(page.Saved);
                url.Add(lastMod);

            }

            return document;
        }

        private XDocument GenerateSitemapXmlContentForNews(SiteDefinition siteDefinition,
            IEnumerable<SitemapPageDetail> publicContentPages)
        {
            var sitemapElement = GetUrlsetElementForNews();
            var document = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), sitemapElement);

            // Add url for each page in sitemap
            foreach (var page in publicContentPages)
            {
                // Periodically check for stop signal
                ThrowIfCancellationRequested();

                var url = new XElement(_xmlns + "url");
                var loc = new XElement(GetLoc(siteDefinition.SiteUrl, page.Url));
                url.Add(loc);

                var newsTag = new XElement(_newsXNamespace + "news",
                    new XElement(_newsXNamespace + "publication",
                        new XElement(_newsXNamespace + "name", GetNameForNews(page)),
                        new XElement(_newsXNamespace + "language", page.Language)),
                    new XElement(_newsXNamespace + "publication_date",
                        GetCommonDateString(page.StartPublish)),
                    new XElement(_newsXNamespace + "title", GetTitleForNews(page)));

                url.Add(newsTag);

                sitemapElement.Add(url);
            }

            return document;
        }

        /// <inheritdoc />
        public ContentReference GetSitemapIndexFileFromMedia(bool isExternalSitemap)
        {
            var sitemapIndexFileName = isExternalSitemap ? ExternalSitemapIndexFileName : InternalSitemapIndexFileName;

            var siteSettingsPage = _contentRepository.GetChildren<SiteSettingsPage>(ContentReference.StartPage).FirstOrDefault();
            if (siteSettingsPage != null && !ContentReference.IsNullOrEmpty(siteSettingsPage.SitemapsContainer))
            {
                var file = _contentRepository
                    .GetChildren<XmlFile>(siteSettingsPage.SitemapsContainer).FirstOrDefault(t =>
                        t.Name.EndsWith(SitemapFileExtension, StringComparison.InvariantCultureIgnoreCase)
                        && string.Equals(t.Name, sitemapIndexFileName, StringComparison.InvariantCultureIgnoreCase));
                return file?.ContentLink;
            }

            _logger.Error("Site container has not been configured in Site Settings page.");
            return null;
        }

        /// <inheritdoc />
        public ContentReference GetSitemapFileFromMedia(bool isExternalSitemap, bool isMarketplace = false)
        {
            var sitemapFileName = isMarketplace ? MarketplaceSitemapFileName : isExternalSitemap ? ExternalSitemapFileName : InternalSitemapFileName;

            var siteSettingsPage = _contentRepository.GetChildren<SiteSettingsPage>(ContentReference.StartPage).FirstOrDefault();
            if (siteSettingsPage != null && !ContentReference.IsNullOrEmpty(siteSettingsPage.SitemapsContainer))
            {
                var file = _contentRepository.GetChildren<XmlFile>(siteSettingsPage.SitemapsContainer)
                    .FirstOrDefault(t => string.Equals(t.Name, sitemapFileName, StringComparison.InvariantCultureIgnoreCase));
                return file?.ContentLink;
            }

            _logger.Error("Sitemap container has not been configured in Site Settings page.");
            return null;
        }

        /// <inheritdoc />
        public ContentReference GetSitemapFileFromMedia(string id, bool isExternalSitemap, bool isMarketplace = false)
        {
            var multipleSitemapNameFormat = isMarketplace ? MultipleMarketplaceSitemapNameFormat : isExternalSitemap ? MultipleExternalSitemapNameFormat : MultipleInternalSitemapNameFormat;

            var siteSettingsPage = _contentRepository.GetChildren<SiteSettingsPage>(ContentReference.StartPage).FirstOrDefault();
            if (siteSettingsPage != null && !ContentReference.IsNullOrEmpty(siteSettingsPage.SitemapsContainer))
            {
                var file = _contentRepository.GetChildren<XmlFile>(siteSettingsPage.SitemapsContainer)
                    .FirstOrDefault(t => string.Equals(t.Name, string.Format(multipleSitemapNameFormat, id), StringComparison.InvariantCultureIgnoreCase));
                return file?.ContentLink;
            }

            _logger.Error("Sitemap container has not been configured in Site Settings page.");
            return null;
        }

        public void DeleteAllSitemapFiles(ContentReference contentFolder)
        {
            var allXmlFiles = _contentRepository.GetChildren<XmlFile>(contentFolder);
            var filenameReg = new Regex(SitemapFileNameRegex, RegexOptions.IgnoreCase);
            var internalFilenameReg = new Regex(InternalSitemapFileNameRegex, RegexOptions.IgnoreCase);
            var marketplaceFilenameReg = new Regex(MarketplaceSitemapFileNameRegex, RegexOptions.IgnoreCase);
            var newsFilenameReg = new Regex(NewsSitemapFileNameRegex, RegexOptions.IgnoreCase);

            // Periodically check for stop signal
            ThrowIfCancellationRequested();

            foreach (var xmlFile in allXmlFiles)
            {
                ThrowIfCancellationRequested();
                
                if (filenameReg.IsMatch(xmlFile.Name) || internalFilenameReg.IsMatch(xmlFile.Name) || marketplaceFilenameReg.IsMatch(xmlFile.Name) || newsFilenameReg.IsMatch(xmlFile.Name))
                {
                    // Delete the old Sitemap files
                    _contentRepository.Delete(xmlFile.ContentLink, true, AccessLevel.NoAccess);
                }
            }
        }

        public void DeleteSitemapFiles(ContentReference contentFolder, SitemapType sitemapType, out string errorMessage)
        {
            
            errorMessage = string.Empty;
            try
            {
                var allXmlFiles = _contentRepository.GetChildren<XmlFile>(contentFolder);
                var regexPattern = sitemapType switch
                {
                    SitemapType.Marketplace => MarketplaceSitemapFileNameRegex,
                    SitemapType.External => SitemapFileNameRegex,
                    SitemapType.Internal => InternalSitemapFileNameRegex,
                    SitemapType.News => NewsSitemapFileNameRegex,
                    _ => throw new ArgumentOutOfRangeException(nameof(sitemapType), sitemapType, null)
                };
                var sitemapRegex = new Regex(regexPattern, RegexOptions.IgnoreCase);

                // Periodically check for stop signal
                ThrowIfCancellationRequested();

                foreach (var xmlFile in allXmlFiles)
                {
                    ThrowIfCancellationRequested();

                    if (sitemapRegex.IsMatch(xmlFile.Name) != true)
                    {
                        continue;
                    }
                    // Delete the old Sitemap files
                    _contentRepository.Delete(xmlFile.ContentLink, true, AccessLevel.NoAccess);
                }
            }
            catch (Exception e)
            {
                errorMessage = $"Delete sitemap file for {sitemapType.AsString()} got error: {e.Message}";
                _logger.Error(e, errorMessage);
            }
            
        }

        /// <inheritdoc />
        public ContentReference UploadSitemapFileToMediaLibrary(SiteDefinition siteDefinition,
            ContentReference containerFolder, string fileName, XDocument xDoc, bool isSitemapIndex = false,
            int multipleSitemapId = 0, bool isMultipleSitemap = false, SitemapType sitemapType = SitemapType.External)
        {
            // Periodically check for stop signal
            ThrowIfCancellationRequested();

            var result = UploadFile<XmlFile>(containerFolder, xDoc, fileName);
            var cacheKeysData = GetSitemapCacheKeys(sitemapType);

            // Flush cache if upload operation is successful
            if (result != null && result != ContentReference.EmptyReference)
            {
                string cacheKey;
                if (!isSitemapIndex)
                {
                    if (isMultipleSitemap)
                    {
                        cacheKey = string.Format(cacheKeysData.Multiple, siteDefinition.Id, multipleSitemapId);
                    }
                    else
                        cacheKey = string.Format(cacheKeysData.FileName, siteDefinition.Id);
                }
                else
                    cacheKey = string.Format(cacheKeysData.IndexFileName, siteDefinition.Id);

                _websiteCache.Remove(cacheKey);
            }

            return result;
        }

        /// <inheritdoc />
        public void Stop()
        {
            StopGeneration = true;
            _cancellationTokenSource.Cancel();
        }

        public bool  FilterPublicContentPage(PublicContentPage page)
        {
            return !string.Equals(page.SearchEngineVisibility, RobotConfiguration.NoindexNofollow)
                   && !string.Equals(page.SearchEngineVisibility, RobotConfiguration.NoindexFollow)
                   && page.LinkType == PageShortcutType.Normal
                   && page.GetType().BaseType != typeof(MarketTagPage)
                   // There could be instances of ErrorPage in database after we removed that type
                   && !string.Equals(page.PageTypeName, "ErrorPage")
                   && page.CheckPublishedStatus(PagePublishedStatus.Published)
                   && !page.IsDeleted
                   && !page.PageLink.CompareToIgnoreWorkID(ContentReference.RootPage)
                   && page.RolesWithReadAccess().Contains("Everyone")
                   && (page is not ProductPage || page.CanonicalLink == null);
        }

        private void UploadSitemapFileToLocation(SiteDefinition siteDefinition, SiteSettingsPage siteSettingsPage,
            List<XDocument> generatedSitemaps, SitemapType sitemapType,out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                var sitemapNameInfo = GetSitemapFilesName(sitemapType);

                // Upload generated sitemap files to sitemap locations.
                for (var i = 0; i < generatedSitemaps.Count; i++)
                {
                    // Periodically check for stop signal
                    ThrowIfCancellationRequested();

                    var fileName = generatedSitemaps.Count > 1
                        ? string.Format(sitemapNameInfo.Multiple,
                            (i + 1).ToString(MultipleSitemapIdFormat))
                        : sitemapNameInfo.FileName;
                    
                    UploadSitemapFileToMediaLibrary(siteDefinition, siteSettingsPage.SitemapsContainer, fileName,
                        generatedSitemaps[i], false, i + 1, generatedSitemaps.Count > 1, sitemapType);
                }

                if (generatedSitemaps.Count > 1)
                {
                    var sitemapIndex = GenerateSitemapIndexXmlContent(siteDefinition, generatedSitemaps.Count);

                    UploadSitemapFileToMediaLibrary(siteDefinition, siteSettingsPage.SitemapsContainer,
                        sitemapNameInfo.IndexFileName, sitemapIndex, true, 0, false, sitemapType);
                }
            }
            catch (Exception e)
            {
                errorMessage =
                    $"Upload sitemap file type:{sitemapType.AsString()} of site: {siteDefinition.Name} got error: {e.Message}";
                _logger.Error(e, errorMessage);
            }
            
        }
        
        private async Task<string> GetAllPagesForSite(SiteSettingsPage siteSettingsPage,
            List<SitemapPageDetail> publicContentPages)
        {
            try
            {
                var pages = await _findHelper.GetPagesVisibleForSitemap(siteSettingsPage, CancellationToken);
                JobMessageScope.OnStatusChanged($"Starting find contents from EpiFind total {pages.Count}");
                publicContentPages.AddRange(pages);
                return string.Empty;
            }
            catch (Exception e)
            {
                var baseMessage = $"Get all pages from find got error";
                var errorMessage = e.Message;
                if (e.InnerException is HttpRequestException httpRequestException)
                {
                    errorMessage = $"[{(int) httpRequestException.StatusCode.GetValueOrDefault(HttpStatusCode.BadGateway)}] {httpRequestException.StatusCode}";
                }
                _logger.Error(e, baseMessage);

                return $"{baseMessage}: {errorMessage}";
            }
        }

        private (string Multiple, string FileName, string IndexFileName) GetSitemapFilesName(SitemapType sitemapType)
        {
            switch (sitemapType)
            {
                case SitemapType.Marketplace:
                    return (MultipleMarketplaceSitemapNameFormat, MarketplaceSitemapFileName,
                        MarketplaceSitemapIndexFileName);
                case SitemapType.External:
                    return (MultipleExternalSitemapNameFormat, ExternalSitemapFileName,
                        ExternalSitemapIndexFileName);
                    
                case SitemapType.Internal:
                    return (MultipleInternalSitemapNameFormat, InternalSitemapFileName, InternalSitemapIndexFileName);
                    
                case SitemapType.News:
                    return (MultipleNewsSitemapNameFormat, NewsSitemapFileName, NewsSitemapIndexFileName);

                default:
                    throw new ArgumentOutOfRangeException(nameof(sitemapType), sitemapType, null);
            }
        }
        
        private (string Multiple, string FileName, string IndexFileName) GetSitemapCacheKeys(SitemapType sitemapType)
        {
            switch (sitemapType)
            {
                case SitemapType.Marketplace:
                    return (MultipleMarketplaceSitemapFileCacheKey, MarketplaceSitemapFileCacheKey,
                        MarketplaceSitemapIndexFileCacheKey);
                case SitemapType.External:
                    return (MultipleExternalSitemapFileCacheKey, ExternalSitemapFileCacheKey,
                        ExternalSitemapIndexFileCacheKey);
                    
                case SitemapType.Internal:
                    return (MultipleInternalSitemapFileCacheKey, InternalSitemapFileCacheKey,
                        InternalSitemapIndexFileCacheKey);
                    
                case SitemapType.News:
                    return (MultipleNewsSitemapFileCacheKey, NewsSitemapFileCacheKey, NewsSitemapIndexFileCacheKey);

                default:
                    throw new ArgumentOutOfRangeException(nameof(sitemapType), sitemapType, null);
            }
        }
        
        /// <summary>
        /// Construct the sitemapindex element & appends appropriate Xml namespace to element.
        /// </summary>
        private XElement GetSitemapIndexElement()
        {
            var element = new XElement(_xmlns + "sitemapindex", new XAttribute("xmlns", _xmlns));
            return element;
        }

        /// <summary>
        /// Construct the urlset element & appends appropriate Xml namespaces to element.
        /// </summary>
        private XElement GetUrlsetElement()
        {
            // Append XML namespaces
            var xmlnsXsi = XNamespace.Get("http://www.w3.org/2001/XMLSchema-instance");
            var xmlnsSchemaLocation = XNamespace.Get("http://www.sitemaps.org/schemas/sitemap/0.9/sitemap.xsd");
            var xmlnsXhtml = XNamespace.Get("http://www.w3.org/1999/xhtml");
            var xmlnsImage = XNamespace.Get("http://www.google.com/schemas/sitemap-image/1.1");
            var xmlnsVideo = XNamespace.Get("http://www.google.com/schemas/sitemap-video/1.1");

            var element = new XElement(_xmlns + "urlset", new XAttribute("xmlns", _xmlns),
                new XAttribute(XNamespace.Xmlns + "xsi", xmlnsXsi),
                new XAttribute(XNamespace.Xmlns + "schemaLocation", xmlnsSchemaLocation),
                new XAttribute(XNamespace.Xmlns + "xhtml", xmlnsXhtml),
                new XAttribute(XNamespace.Xmlns + "image", xmlnsImage),
                new XAttribute(XNamespace.Xmlns + "video", xmlnsVideo));
            return element;
        }
        
        /// <summary>
        /// Construct the urlset element & appends appropriate Xml namespaces to element.
        /// </summary>
        private XElement GetUrlsetElementForNews()
        {
            // Append XML namespaces
            var element = new XElement(_xmlns + "urlset", new XAttribute("xmlns", _xmlns),
                new XAttribute(XNamespace.Xmlns + "news", _newsXNamespace));
            return element;
        }

        /// <summary>
        /// Creates a loc node with the page URL.
        /// </summary>
        /// <param name="siteUrl">Site base url (ie http://site.com)</param>
        /// <param name="url">Realtive URL for the page (/page)</param>
        /// <returns>loc node with full URL to the page.</returns>
        private XElement GetLoc(Uri siteUrl, string url)
        {
            return new XElement(_xmlns + "loc", new Uri(siteUrl, url).ToString());
        }

        /// <summary>
        /// Create the xml element with the last modified date of a page.
        /// </summary>
        /// <param name="dateTime">The dateTime.</param>
        /// <returns></returns>
        private XElement GetLastMod(DateTime dateTime)
        {
            return new XElement(_xmlns + "lastmod", GetCommonDateString(dateTime));
        }

        private string GetCommonDateString(DateTime? dateTime)
        {
            return dateTime?.ToString("yyyy-MM-ddTHH:mm:sszzz");
        }

        /// <summary>
        /// Saving XML document file into an asset folder
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="contentLink">Asset folder link</param>
        /// <param name="xDoc">The XML document</param>
        /// <param name="fileName">The file name</param>
        /// <returns></returns>
        private ContentReference UploadFile<T>(ContentReference contentLink, XDocument xDoc, string fileName) where T : MediaData
        {
            var blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
            var file = _contentRepository.GetDefault<XmlFile>(contentLink);
            var blob = blobFactory.CreateBlob(file.BinaryDataContainer, $".{SitemapFileExtension}");
            using (var s = blob.OpenWrite())
            {
                var ws = new StreamWriter(s);
                StringWriter wr = new Utf8StringWriter();
                xDoc.Save(wr, SaveOptions.DisableFormatting);
                ws.WriteLine(wr.ToString());
                ws.Flush();
            }
            file.Name = fileName;
            file.BinaryData = blob;
            _contentRepository.Save(file, SaveAction.Publish, AccessLevel.NoAccess);
            return file.ContentLink;
        }

        /// <inheritdoc />
        public ContentReference GetSitemapFileFromMediaForNews()
        {
            var siteSettingsPage = _contentRepository.GetChildren<SiteSettingsPage>(ContentReference.StartPage).FirstOrDefault();
            if (siteSettingsPage != null && !ContentReference.IsNullOrEmpty(siteSettingsPage.SitemapsContainer))
            {
                var file = _contentRepository.GetChildren<XmlFile>(siteSettingsPage.SitemapsContainer)
                    .FirstOrDefault(t => string.Equals(t.Name, NewsSitemapFileName, StringComparison.InvariantCultureIgnoreCase));
                return file?.ContentLink;
            }

            _logger.Error("Sitemap container has not been configured in Site Settings page.");
            return null;
        }
        
        private List<SitemapGeneratorInfo> GenerateSitemaps(SiteDefinition siteDefinition, SiteSettingsPage settingsPage,
            IList<SitemapPageDetail> publicContentPages)
        {
           var sitemapData = new List<SitemapGeneratorInfo>
           {
               CreateSitemap(siteDefinition, settingsPage, SitemapType.Marketplace, publicContentPages),
               CreateSitemap(siteDefinition, settingsPage, SitemapType.External, publicContentPages),
               CreateSitemap(siteDefinition, settingsPage, SitemapType.Internal, publicContentPages),
               CreateSitemap(siteDefinition, settingsPage, SitemapType.News, publicContentPages)
           };


           return sitemapData;

        }

        private SitemapGeneratorInfo CreateSitemap(SiteDefinition siteDefinition, SiteSettingsPage settingsPage,
            SitemapType sitemapType, IList<SitemapPageDetail> publicContentPages)
        {
            XDocument CreateDocument(IList<SitemapPageDetail> pages)
            {
                ThrowIfCancellationRequested();

                var document = sitemapType is SitemapType.News
                    ? GenerateSitemapXmlContentForNews(siteDefinition, pages)
                    : GenerateSitemapXmlContent(siteDefinition, pages);

                return document;
            }
            
            List<XDocument> CreateDocuments(IList<SitemapPageDetail> pages)
            {
                var documents = new List<XDocument>();
                if (pages.Any())
                {
                    var pagesChunks = pages.Chunk(SitemapMaxNumberOfEntries).ToList();
                    documents.AddRange(pagesChunks.Select(CreateDocument));
                }
                else
                {
                    documents.Add(CreateDocument(pages));
                }

                return documents;
            }

            var result = new SitemapGeneratorInfo
            {
                SitemapType = sitemapType,
            };
            try
            {
                var filterPages = sitemapType switch
                {
                    SitemapType.Marketplace => publicContentPages.Where(IsMarketplaceContent).ToList(),
                    SitemapType.External => publicContentPages.Where(p => !p.ExcludeFromSiteMap).ToList(),
                    SitemapType.Internal => publicContentPages.Where(p => !IsMarketplaceContent(p)).ToList(),
                    SitemapType.News => publicContentPages.Where(IsValidNewsOrPressRelease).ToList(),
                    _ => throw new ArgumentOutOfRangeException(nameof(sitemapType), sitemapType, null)
                };

                var documents = CreateDocuments(filterPages);
                DeleteSitemapFiles(settingsPage.SitemapsContainer, sitemapType, out var errorMessage);
                result.AddNonEmptyError(errorMessage);

                UploadSitemapFileToLocation(siteDefinition, settingsPage, documents, sitemapType, out errorMessage);
                result.AddNonEmptyError(errorMessage);

                result.Documents = documents;
            }
            catch (Exception e)
            {
                var message = $"Create sitemap {sitemapType.AsString()} got error";
                _logger.Error(e, message);
                result.AddNonEmptyError($"{message}: {e.Message}");
            }

            return result;
        }

        private string GetTitleForNews(SitemapPageDetail currentPage)
        {
            return !string.IsNullOrWhiteSpace(currentPage.MetaTitle) ? currentPage.MetaTitle : !string.IsNullOrWhiteSpace(currentPage.Heading) ? currentPage.Heading : currentPage.PageName;
        }

        private string GetNameForNews(SitemapPageDetail currentPage)
        {
            return !string.IsNullOrWhiteSpace(currentPage.Heading) ? currentPage.Heading : currentPage.PageName;
        }
        
        private bool IsMarketplaceContent(SitemapPageDetail page)
        {
            return MarketPlaceContentTypeIds.Contains(page.ContentTypeId);
        }
        
        private bool IsValidNewsOrPressRelease(SitemapPageDetail page)
        {
            if (page.StartPublish < DateTime.Now.AddDays(-2))
            {
                return false;
            }
            
            if (page.ContentTypeTag == null)
                return false;

            var isTagPage = _contentRepository.TryGet(page.ContentTypeTag, out TagPage tagPage);
            return isTagPage && (tagPage.Name.Equals(ContentTypeName.News) || tagPage.Name.Equals(ContentTypeName.PressRelease));
        }

        private void ThrowIfCancellationRequested()
        {
            CancellationToken.ThrowIfCancellationRequested();
        }
        
    }
}

public class SitemapPageDetail
{
    
    public ContentReference ContentLink { get; set; }
    
    public int ContentTypeId { get; set; }

    public string Url { get; set; }
            
    public string Title { get; set; }
    
    public string Heading { get; set; }
    
    public string PageName { get; set; }
            
    public DateTime Changed { get; set; }
    
    public DateTime Saved { get; set; }
    
    public DateTime? StartPublish { get; set; }
    
    public string MetaTitle { get; set; }
    
    public string MetaDescription { get; set; }
    
    
    public string Language { get; set; }
    
    public ContentReference ContentTypeTag { get; set; }
    
    public bool ExcludeFromSiteMap { get; set; }
            
}