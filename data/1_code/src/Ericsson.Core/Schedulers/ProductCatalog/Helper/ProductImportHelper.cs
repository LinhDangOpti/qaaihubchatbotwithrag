using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Cms;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Dds;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Cms.Shell.UI.Rest.Internal;
using EPiServer.Cms.Shell.UI.Rest.Models;
using EPiServer.DataAccess;
using EPiServer.Formatters;
using EPiServer.Framework;
using EPiServer.Framework.Cache;
using EPiServer.Web.Routing;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels;

namespace Ericsson.Core.Schedulers.ProductCatalog.Helper
{
    public class ProductImportHelper : IProductImportHelper
    {
        private readonly IWebsiteLogger _logger;
        private readonly IProductReaderHelper _productReaderHelper;
        private readonly IProductSearchHelper _productSearchHelper;
        private readonly IProductPageCreatorHelper _pageCreatorHelper;
        private readonly IContentRepository _contentRepository;

        private ReferencedContentResolver ReferencedContentResolver =>
            ServiceLocator.Current.GetInstance<ReferencedContentResolver>();
        private readonly IBaseDdsService<ProductCatalogConfig> _ddsService;
        private readonly ContentEventIndexer _contentEventIndexer;
        private readonly ICfCacheService _cacheService;
        private readonly IUrlResolver _urlResolver;
        private readonly IContentStoreModelCreator _contentStoreModelCreator;
        private readonly IContentLanguageAccessor _contentLanguageAccessor;
        private readonly IContentChangeManager _contentChangeManager;
        private readonly IObjectInstanceCache _objectInstanceCache;
        private readonly SystemTextJsonSettingsOptions _jsonSettingsOptions;
        private readonly IUserImpersonation _userImpersonation;
        private readonly IRAppService _rAppService;

        private List<ProductPage> _cmsProductsBeforeImport = new();
        private StringBuilder _internalLogMessages = new();

        public ProductImportHelper(IContentRepository contentRepository, 
            IWebsiteLogger logger,
            IProductReaderHelper productReaderHelper,
            IProductSearchHelper productSearchHelper, 
            IProductPageCreatorHelper pageCreatorHelper,
            IBaseDdsService<ProductCatalogConfig> ddsService,
            ContentEventIndexer contentEventIndexer,
            ICfCacheService cacheService, 
            IUrlResolver urlResolver, 
            IContentChangeManager contentChangeManager,
            IContentStoreModelCreator contentStoreModelCreator, 
            IContentLanguageAccessor contentLanguageAccessor,
            IObjectInstanceCache objectInstanceCache, 
            SystemTextJsonSettingsOptions jsonSettingsOptions, 
            IUserImpersonation userImpersonation, 
            IRAppService rAppService)
        {
            _logger = logger;
            _productReaderHelper = productReaderHelper;
            _productSearchHelper = productSearchHelper;
            _pageCreatorHelper = pageCreatorHelper;
            _contentRepository = contentRepository;
            _ddsService = ddsService;
            _contentEventIndexer = contentEventIndexer;
            _cacheService = cacheService;
            _urlResolver = urlResolver;
            _contentChangeManager = contentChangeManager;
            _contentStoreModelCreator = contentStoreModelCreator;
            _contentLanguageAccessor = contentLanguageAccessor;
            _jsonSettingsOptions = jsonSettingsOptions;
            _userImpersonation = userImpersonation;
            _objectInstanceCache = objectInstanceCache;
            _rAppService = rAppService;
        }

        public void ImportFromProductCatalog(CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> messages, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<ProductPage> importedProductPages)
        {
            var ddsConfigurations = _ddsService.ListAll().FirstOrDefault();

            if (ddsConfigurations == null)
            {
                var message =
                    "Settings page is not set in admin product catalog configuration. Please contact Administrator.";
                _logger.Error(message);
                errors.Enqueue(message);
                return;
            }

            try
            {
                // Execute the code under Service Account principal
                var executingPrincipal = PrincipalInfo.CurrentPrincipal;
                var servicePrincipal = _userImpersonation.CreatePrincipal(Global.Principals.ServiceAccount);
                Thread.CurrentPrincipal = servicePrincipal;

                var settingsPage =
                    _contentRepository.Get<SiteSettingsPage>(new ContentReference(ddsConfigurations.SiteSettingPageId));

                if (settingsPage.ProductPagesContainer == null)
                {
                    var message = "Portfolio page container is not set in site settings page.";
                    _logger.Error(message);
                    errors.Enqueue(message);
                    return;
                }

                if (ContentReference.IsNullOrEmpty(settingsPage.PortfolioTag))
                {
                    var message = "Portfolio tag is not set in site settings page.";
                    _logger.Error(message);
                    errors.Enqueue(message);
                    return;
                }

                // Pass category tags to portfolio page creator method to 
                var categoryTags = !ContentReference.IsNullOrEmpty(settingsPage.CategoryTagContainer)
                    ? _contentRepository.GetChildren<TagPage>(settingsPage.CategoryTagContainer).ToList()
                    : [];
                
                var response = _productReaderHelper.ReadProductStructure().GetAwaiter().GetResult();

                var productStructure = response?.Products.ToList() ?? [];

                if (productStructure.Count <= 0)
                {
                    errors.Enqueue("Product Structure is empty");
                    return;
                }

                _cmsProductsBeforeImport = _productSearchHelper.GetAllProductPages(settingsPage.ProductPagesContainer);

                var productPagesUpdated = new ConcurrentQueue<string>();
                
                //product pages which are direct child to root product catalog start page
                var rootProductPages = productStructure.Where(x => !x.ParentProducts.Any()).ToList();

                // keep track of upserted product code to optimize the performance when checking if the product page
                // rApp filter value exist in DB or not which will reduce unnecessary db call
                var upsertedRAppProductCode = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                
                foreach (var product in rootProductPages)
                {
                    var createdPage = ImportSingleProduct(cancellationTokenSource,
                        onStatusChanged, importedPages, errors, messages, deletedPages, productPagesUpdated,
                        importedProductPages, product, null, settingsPage.ProductPagesContainer,
                        settingsPage.PortfolioTag, categoryTags, upsertedRAppProductCode);

                    if (createdPage == null)
                        throw new Exception("Unable to import single product page");
                    
                    if (product.SubProducts != null)
                    {
                        TraverseChildPages(settingsPage.PortfolioTag, categoryTags, cancellationTokenSource,
                            onStatusChanged, importedPages, errors, messages, deletedPages, productPagesUpdated,
                            importedProductPages, product, productStructure, createdPage, upsertedRAppProductCode);
                    }
                }

                RemoveOldData(settingsPage, errors, messages, deletedPages);

                // Switch thread principal to service principal to avoid overloading Find & CDN with requests.
                Thread.CurrentPrincipal = servicePrincipal;

                // Post process imported pages (sort order, canonical links)
                var allProductFromDb = _productSearchHelper.GetAllProductPages(settingsPage.ProductPagesContainer);
                _pageCreatorHelper.UpdateCanonicalLinks(allProductFromDb);
                _pageCreatorHelper.PostImportProcess(productStructure, allProductFromDb);

                // Need to get the pages again to reflect changes in the previous step.
                var productPagesWithoutContentType = _productSearchHelper
                    .GetAllProductPages(settingsPage.ProductPagesContainer)
                    .Where(t => t.ContentTypeTag == null).ToList();
                _pageCreatorHelper.SetContentTypeTag(productPagesWithoutContentType, settingsPage);

                // Restore thread's original principal info
                Thread.CurrentPrincipal = executingPrincipal;

                // Trigger Find reindex all product pages
                allProductFromDb.ForEach(t => _contentEventIndexer.SavingContent(t));

                //Purge CF cache
                string productPageContainerPublishUrl =
                    _urlResolver.GetUrl(settingsPage.ProductPagesContainer).Replace("https://", "");
                ISet<string> prefixes = new HashSet<string> {productPageContainerPublishUrl};
                _cacheService.PurgeAsync(prefixes, CachedContentType.Prefixes);
                
                // Delete unused rApp filters and values
                _rAppService.DeleteUnusedRAppFiltersAndValuesAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                var message = $"Error occurred while importing pages - '{ex.Message}'";
                _logger.Error(ex, message);
                errors.Enqueue(message);
                if (_internalLogMessages.Length > 0)
                {
                    _logger.Error($"Internal messages {_internalLogMessages}");
                }
            }
        }

        //Traverse child pages iteratively to create all child pages 
        public void TraverseChildPages(PageReference portfolioTag, List<TagPage> categoryTags,
            CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> messages, ConcurrentQueue<string> deletedPages,
            ConcurrentQueue<string> productsUpdated, ConcurrentBag<ProductPage> importedProductPages,
            Product product, List<Product> productStructure, ContentReference parentPage,
            ConcurrentDictionary<string, bool> upsertedRAppProductCode)
        {
            // Periodically check for job stop signal
            if (cancellationTokenSource.IsCancellationRequested)
                return;

            product?.SubProducts?.ForEach(subProduct =>
            {
                var subProductFromStructure = productStructure.FirstOrDefault(x => x.Code == subProduct.Code);

                var createdPage = ImportSingleProduct(cancellationTokenSource,
                    onStatusChanged, importedPages, errors, messages, deletedPages, productsUpdated,
                    importedProductPages, subProductFromStructure, product, parentPage, portfolioTag, categoryTags,
                    upsertedRAppProductCode);

                if (createdPage == null)
                    throw new Exception("Unable to import single product page");
                
                TraverseChildPages(portfolioTag, categoryTags, cancellationTokenSource,
                    onStatusChanged, importedPages, errors, messages, deletedPages, productsUpdated,
                    importedProductPages, subProductFromStructure, productStructure, createdPage, upsertedRAppProductCode);
            });
        }

        public ContentReference ImportSingleProduct(CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> messages, ConcurrentQueue<string> deletedPages,
            ConcurrentQueue<string> productsUpdated, ConcurrentBag<ProductPage> importedProductPages,
            Product product, Product? parent, ContentReference parentPageLink, PageReference portfolioTag,
            List<TagPage> categoryTags, ConcurrentDictionary<string, bool> upsertedRAppProductCodes)
        {
            // Periodically check for job stop signal
            if (cancellationTokenSource.IsCancellationRequested)
                return null;

            if (product != null && !string.IsNullOrEmpty(product.Name) && !string.IsNullOrEmpty(product.Code))
            {
                try
                {
                    // will try to pick product from cms which create fewest changes,
                    // 1. if api product has the same code and parent code in cms
                    // 2. otherwise, try to map api product to cms product which doesn't match any item in api structure
                    var cmsProductsSameCode = _cmsProductsBeforeImport.Where(p => p.Code == product.Code).ToList();

                    ProductPage matchCmsPage = null;

                    var apiParentsCode = product.ParentProducts?.Select(p => p.Code).ToList() ?? new List<string>();
                    foreach (var cmsPage in cmsProductsSameCode)
                    {
                        if (cmsPage.ParentLink.ID == parentPageLink?.ID)
                        {
                            matchCmsPage = cmsPage;
                            break;
                        }

                        var productParentPage = _contentRepository.Get<IContent>(cmsPage.ParentLink) as ProductPage;
                        // if cms parent page has code in parent api code, we memorize that item as found item
                        // it can be change if we found exactly item that has code and parent link same with current api data import
                        if (apiParentsCode.Contains(productParentPage?.Code))
                        {
                            matchCmsPage = cmsPage;
                            continue;
                        }

                        // only assign match page if no parent code found above
                        // when run this case, mean that the product has been move from existing parent to another parent in cms 
                        matchCmsPage ??= cmsPage;
                    }

                    if (matchCmsPage != null)
                    {
                        _cmsProductsBeforeImport.Remove(matchCmsPage);
                        if (matchCmsPage.ParentLink.ID != parentPageLink?.ID)
                        {
                            _contentRepository.Move(matchCmsPage.ContentLink, parentPageLink, AccessLevel.NoAccess,
                                AccessLevel.NoAccess);
                        }
                    }

                    // cache product api to reduce external api fetching
                    if (!_objectInstanceCache.TryGet<ProductDetailsResponse>(product.Code, ReadStrategy.Immediate, out var response))
                    {
                        response = _productReaderHelper.ReadProductDetails(product.Code).GetAwaiter().GetResult();

                        _objectInstanceCache.Insert(product.Code, response,
                            new CacheEvictionPolicy(TimeSpan.FromMinutes(5), CacheTimeoutType.Absolute));
                    }

                    var detailedProduct = response?.Product;

                    if (detailedProduct == null)
                        return null;

                    // Do not update product if modified date earlier than last job's execution date
                    if (matchCmsPage != null && 
                        DateTime.Compare(detailedProduct.ModifiedTime, matchCmsPage.ApiModifiedTime.ToUniversalTime()) < 0)
                    {
                        return matchCmsPage.ContentLink;
                    }
                    
                    //Merge product header from Structure and details from Detail api.
                    var completeProduct = SetProductProperties(product, detailedProduct);

                    return _pageCreatorHelper.CreateOrUpdateProductPage(completeProduct, cancellationTokenSource.Token,
                        matchCmsPage, parentPageLink, portfolioTag, categoryTags, importedPages,
                        errors, onStatusChanged, productsUpdated, importedProductPages, upsertedRAppProductCodes);
                }
                catch (Exception ex)
                {
                    var message =
                        $"Error occurred while importing product - '{product.Code} - {product.Name} - {ex.Message}'";
                    _logger.Error(ex, message);
                    errors.Enqueue(message);
                }
            }
            else
            {
                var message =
                    $"{product?.Code} - {product?.Name} Product is empty or does not have mandatory fields set.";
                _logger.Error(message);
                errors.Enqueue(message);
            }

            return null;
        }

        public Product SetProductProperties(Product completeProduct, Product productDetail)
        {
            completeProduct.Benefits = productDetail.Benefits;
            completeProduct.CustomTabs = productDetail.CustomTabs;
            completeProduct.Description = productDetail.Description;
            completeProduct.Heading = productDetail.Heading;
            completeProduct.Preamble = productDetail.Preamble;
            completeProduct.CreationTime = productDetail.CreationTime;
            completeProduct.ModifiedTime = productDetail.ModifiedTime;
            completeProduct.Documents = productDetail.Documents;
            completeProduct.Highlights = productDetail.Highlights;
            completeProduct.Links = productDetail.Links;
            completeProduct.Image = productDetail.Image;
            completeProduct.ImageAltText = productDetail.ImageAltText;
            completeProduct.Thumbnail = productDetail.Thumbnail;
            completeProduct.ThumbnailAltText = productDetail.ThumbnailAltText;
            completeProduct.Keywords = productDetail.Keywords;
            completeProduct.CategoryTags = productDetail.CategoryTags;
            completeProduct.MetaDescription = productDetail.MetaDescription;
            completeProduct.BrowserTitle = productDetail.BrowserTitle;
            completeProduct.Classification = productDetail.Classification;

            completeProduct.ErkPlay = new ErkPlayId
            {
                Code = productDetail.ErkPlay?.Code,
                KalturaId = productDetail.ErkPlay?.KalturaId,
                ObjectId = productDetail.ErkPlay?.ObjectId,
                ThumbUrl = productDetail.ErkPlay?.ThumbUrl,
            };

            return completeProduct;
        }

        private void RemoveOldData(SiteSettingsPage siteSettingsPage, ConcurrentQueue<string> errors,
            ConcurrentQueue<string> messages, ConcurrentQueue<string> deletedPages)
        {
            if (!_cmsProductsBeforeImport.Any())
            {
                return;
            }

            // sort by ancestors level to make sure leaves items always run first
            var sortedContents = _cmsProductsBeforeImport.OrderByDescending(p => p.Ancestors().Count()).ToList();

            var newCmsProductsList = _productSearchHelper.GetAllProductPages(siteSettingsPage.ProductPagesContainer)
                .Where(_ => _cmsProductsBeforeImport.All(c => c.ContentLink.ID != _.ContentLink.ID)).ToList();
            
            // we need to create an admin user to update content through api
            Thread.CurrentPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>()
            {
                new(ClaimTypes.Role, "Administrators"),
            }, "job importer"));

            // always delete from leaves item first
            foreach (var removedCmsProduct in sortedContents)
            {
                
                try
                {
                    var otherVersionInDb = newCmsProductsList.FirstOrDefault(p =>
                        p.Code == removedCmsProduct.Code);
                    if (otherVersionInDb == null)
                    {
                        var referToRemoveProduct =
                            ReferencedContentResolver.GetReferenceList(removedCmsProduct.ContentLink).ToList();
                        if (referToRemoveProduct.Any())
                        {
                            var warningMessage =
                                $"Contents {GetContentInfo(removedCmsProduct)} was removed out of cms, but still has references to {string.Join(", ", referToRemoveProduct.Select(_ => $"{_.ContentLink}-{_.Language}"))}";
                            AppendInternalMessage(warningMessage);
                            messages.Enqueue(warningMessage);
                        }

                        continue;
                    }
                    var migrateSummary =
                        $"migrate link from {GetContentInfo(removedCmsProduct)} to {GetContentInfo(otherVersionInDb)}";
                    
                    var migrateErrors = MigrateProductRelatedLinks(removedCmsProduct, otherVersionInDb);
                    if (migrateErrors.Any())
                    {
                        errors.Enqueue($"{migrateSummary} has errors: {string.Join(", ", migrateErrors)}");
                    }
                }
                catch (Exception e)
                {
                    var migrateErrors = $"Migrate links of content {GetContentInfo(removedCmsProduct)}";
                    _logger.Error(e,$"{migrateErrors}");
                    errors.Enqueue($"{migrateErrors} has errors: {e.Message}");
                }
               
            }

            // revert back the principal to remove deleted item out of index
            Thread.CurrentPrincipal = null;
            foreach (var removeProduct in sortedContents)
            {
                try
                {
                    if (_contentRepository.TryGet<IContent>(removeProduct.ContentLink, out _))
                    {
                        _contentRepository.Move(removeProduct.ContentLink, ContentReference.WasteBasket, AccessLevel.NoAccess, AccessLevel.NoAccess);
                    }
                }
                catch (Exception e)
                {
                    var contentInfo = GetContentInfo(removeProduct);
                    errors.Enqueue($"Remove content {contentInfo}: {e.Message}");
                    _logger.Error(e, $"Remove content {contentInfo}: {e.Message}");
                }
                deletedPages.Enqueue(removeProduct.Name);

            }
        }

        /// <summary>
        /// Update all links of removed product to new import product
        /// </summary>
        /// <param name="removedContent">will be removed product</param>
        /// <param name="newContent">new product from api</param>
        /// <returns>error message while updating contents</returns>
        public IList<string> MigrateProductRelatedLinks(ProductPage removedContent, ProductPage newContent)
        {
            var results = new List<string>();

            // common format of content in other related fields
            var oldContentGuidStr = removedContent.ContentGuid.ToString("N");
            var newContentGuidStr = newContent.ContentGuid.ToString("N");

            string GetUrlInXhtml(ProductPage content)
            {
                // the format of content if it was dropped into a Xhtml String
                var url = _urlResolver.GetUrl(content.ContentLink, content.Language.Name,
                    new VirtualPathArguments
                    {
                        ForceAbsolute = true
                    });
                return
                    $"{new Uri(url).LocalPath},,{content.ContentLink.ID}";
            }

            var oldUrl = GetUrlInXhtml(removedContent);
            var newUrl = GetUrlInXhtml(newContent);
            var oldContentId = $"\"{removedContent.ContentLink.ID}\"";
            var newContentId = $"\"{newContent.ContentLink.ID}\"";
            var replacementDictionary = new Dictionary<string, string>()
            {
                {oldUrl, newUrl},
                {oldContentId, newContentId},
                {oldContentGuidStr, newContentGuidStr}
            };
            var referToRemoveProduct =
                ReferencedContentResolver.GetReferenceList(removedContent.ContentLink);
            var queryParameters = new DefaultQueryParameters
            {
                TypeIdentifiers = new List<string>(),
                AllParameters = [],
                AllLanguages = true
            };

            var migrateSummary =
                $"Migrate links of content from {GetContentInfo(removedContent)} to {GetContentInfo(newContent)}";
            foreach (var referenceInformation in referToRemoveProduct)
            {
                if (_cmsProductsBeforeImport.Any(_ => _.ContentLink.ID == referenceInformation.ContentLink.ID))
                {
                    AppendInternalMessage($"{migrateSummary} link to deleted item");
                    continue;
                }

                var content =
                    _contentRepository.Get<IContent>(referenceInformation.ContentLink,
                        new CultureInfo(referenceInformation.Language));
                var contentInfo = GetContentInfo(content);


                var migrateData = new StringBuilder(contentInfo);
                try
                {
                    var dataStoreModel =
                        _contentStoreModelCreator.CreateContentDataStoreModel<ContentDataStoreModel>(content,
                            queryParameters);
                    var updateProperties = new Dictionary<string, string>();
                    foreach (var property in dataStoreModel.Properties)
                    {
                        // we propose that user will not drop and drag page content to content area
                        if (property.Value is ContentArea or null)
                        {
                            continue;
                        }

                        var propChanged = false;
                        var jsonValue = System.Text.Json.JsonSerializer.Serialize(property.Value,
                            _jsonSettingsOptions.SerializerOptions.JsonSerializerOptions);

                        if (string.IsNullOrWhiteSpace(jsonValue))
                        {
                            continue;
                        }

                        // ignore case content area, we will not directly drop and drag a product page to any content area
                        // replace content in ContentReference, IList<ContentReference>, LinkItem, LinkCollection...
                        foreach (var (oldVal, newVal) in replacementDictionary)
                        {
                            if (!jsonValue.Contains(oldVal))
                            {
                                continue;
                            }
                            propChanged = true;
                            jsonValue = jsonValue.Replace(oldVal, newVal);
                        }
                      
                        if (propChanged)
                        {
                            updateProperties.Add(property.Key, jsonValue);
                        }
                    }

                    if (!updateProperties.Any())
                    {
                        continue;
                    }

                    migrateData.Append($"Migrate fields: {string.Join(", ", updateProperties.Select(_ => _.Key))}");

                    // update language for current request to proceed updating api
                    _contentLanguageAccessor.SetPreferredCulture(referenceInformation.Language);
                    // this line to keep modified date and user name
                    ContextCache.Current["PageSaveDB:PageSaved"] = true;
                    var updateResult = _contentChangeManager.UpdateContentProperties(content.ContentLink,
                        updateProperties,
                        SaveAction.Patch | SaveAction.ForceCurrentVersion | SaveAction.SkipValidation);
                    ContextCache.Current["PageSaveDB:PageSaved"] = null;
                    if (!updateResult.Successful)
                    {
                        results.Add(
                            $" - Update links of content error {migrateData}: {string.Join(", ", updateResult.ValidationErrors.Select(e => e.ErrorMessage))}");
                    }
                    else
                    {
                        AppendInternalMessage($" {migrateSummary}: {migrateData} successfully");
                    }
                }
                catch (Exception e)
                {
                    _logger.Error(e, $"Update links {migrateSummary} of content error {migrateData}");
                    results.Add(
                        $" - Update links of content error {GetContentInfo(content)}: {e.Message}");
                }
            }

            return results;
        }

        private string GetContentInfo(IContent content)
        {
            return $"{content.Name}-{content.ContentLink}";
        }

        private void AppendInternalMessage(string message)
        {
            _internalLogMessages.AppendLine($"{DateTime.UtcNow} - {message}");
        }
    }
}