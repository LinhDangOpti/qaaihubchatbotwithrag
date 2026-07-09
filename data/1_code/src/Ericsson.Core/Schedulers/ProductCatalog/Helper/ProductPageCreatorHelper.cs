using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Filters;
using EPiServer.Security;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Core.Business;
using Ericsson.Core.Services.Interfaces.Configuration;
using ProductPageComponents=Ericsson.Core.Models.Pages.ProductPageComponents;

namespace Ericsson.Core.Schedulers.ProductCatalog.Helper
{
    public class ProductPageCreatorHelper : IProductPageCreatorHelper
    {
        private readonly IWebsiteLogger _logger;
        private readonly IContentRepository _contentRepository;
        private readonly IEriDocHelper _eriDocHelper;
        private readonly ContentLocator _contentLocator;
        private readonly IRAppService _rAppService;
        private readonly ISettingRepository _settingRepository;
        
        private const int AttemptsToPublish = 5;

        public ProductPageCreatorHelper(
            IWebsiteLogger logger, 
            IContentRepository contentRepository, 
            IEriDocHelper eriDocHelper, 
            ContentLocator contentLocator, 
            IRAppService rAppService, 
            ISettingRepository settingRepository)
        {
            _logger = logger;
            _contentRepository = contentRepository;
            _eriDocHelper = eriDocHelper;
            _contentLocator = contentLocator;
            _rAppService = rAppService;
            _settingRepository = settingRepository;
        }

        public ContentReference CreateOrUpdateProductPage(Product product, CancellationToken cancellationToken,
            ProductPage productPageFromDb, ContentReference parentPage, PageReference portfolioTag, List<TagPage> categoryTags,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<ProductPage> importedProducts, 
            ConcurrentDictionary<string, bool> upsertedRAppProductCodes)
        {
            // Periodically check for cancel signal
            if (cancellationToken.IsCancellationRequested)
                return null;
            
            ContentReference productPageReference;
            
            if (productPageFromDb == null)
            {
                var productPage = _contentRepository.GetDefault<ProductPage>(parentPage);

                productPageReference = CreateOrUpdateProductPage(product, productPage, portfolioTag, categoryTags, importedPages, errors, changeStatus, updatedPages, importedProducts, false);
            }
            else
            {
                // Periodically check for cancel signal
                if (cancellationToken.IsCancellationRequested)
                    return null;

                // Skip the product if it has not been updated or do not have any documents or no change in classification.
                if (TimeZoneInfo.ConvertTimeToUtc(productPageFromDb.ApiModifiedTime) == product.ModifiedTime && 
                    !_eriDocHelper.HasAnyDocumentChanged(productPageFromDb, product) &&
                    !IsClassificationChanged(product, productPageFromDb))
                {
                    return productPageFromDb.ContentLink;
                }

                var productPage = _contentLocator.CreateWritableClone(_contentRepository.Get<ProductPage>(productPageFromDb.ContentLink));

                updatedPages.Enqueue($"{productPageFromDb.ContentLink.ID}");

                productPageReference = CreateOrUpdateProductPage(product, productPage, portfolioTag, categoryTags, importedPages, errors, changeStatus, updatedPages, importedProducts, true);
            }

            if (upsertedRAppProductCodes.TryAdd(product.Code, true))
            {
                // Update rApp product filters in database
                var classificationKeyValuePairs = ConvertClassificationJsonStringToKeyValuePairs(product.Classification);

                _rAppService.UpsertProductRAppFiltersAsync(product.Code, classificationKeyValuePairs).GetAwaiter().GetResult();
            }
            
            return productPageReference;
        }

        public ContentReference CreateOrUpdateProductPage(Product product, ProductPage page, PageReference portfolioTag, List<TagPage> categoryTags,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<ProductPage> importedProducts, bool pageExistsInDb)
        {
            var createdPage = new ContentReference();

            // Set tags for portfolio page
            if (!ContentReference.IsNullOrEmpty(portfolioTag))
                page.ContentTypeTag = portfolioTag;

            // Read content type tags from keywords
            if (product.CategoryTags != null && product.CategoryTags.Any())
            {
                //get the three first categories available
                var existingIds = product.CategoryTags.Where(t => categoryTags.Any(j => j.ContentLink.ID == t))
                    .Select(t => t)
                    .Take(3)
                    .ToList();

                page.ContentTags = categoryTags.Where(t => existingIds.Any(j => j == t.ContentLink.ID))
                    .Select(t => t.ContentLink)
                    .ToList();
            }
            else
            {
                page.ContentTags = null;
            }

            if (!string.IsNullOrWhiteSpace(product.MetaDescription))
            {
                page.MetaDescription = product.MetaDescription;
            }
            else
            {
                // Use preamble for meta description if available.
                if (!string.IsNullOrWhiteSpace(product.Preamble))
                {
                    page.MetaDescription = product.Preamble;
                }
                else
                {
                    if (!string.IsNullOrEmpty(product.Description))
                    {
                        var plainDescription = StringHelpers.StripHTML(product.Description);
                        page.MetaDescription = plainDescription.IndexOf(".", StringComparison.Ordinal) != -1 ?
                            plainDescription.Substring(0, plainDescription.IndexOf(".", StringComparison.Ordinal) + 1) : plainDescription;
                    }
                }
            }

            // Use heading if available
            if (!string.IsNullOrWhiteSpace(product.Heading))
            {
                page.Heading = product.Heading;
            }

            page.PageName = page.Title = product.Name;
            page.MetaTitle = !string.IsNullOrWhiteSpace(page.BrowserTitle) ? page.BrowserTitle : product.Name;

            if (!pageExistsInDb)
            {
                page.ContentGuid = Guid.NewGuid();
            }

            // Update meta keywords
            if (product.Keywords != null && product.Keywords.Any())
            {
                page.Keywords = page.MetaKeywords = product.Keywords;
            }
            else
            {
                page.Keywords = page.MetaKeywords = null;
            }

            page.Benefits = product.Benefits != null ? ConvertToProductPageBenefits(product.Benefits.OrderBy(t => t.SortOrder).ToList()) : null;
            page.Code = product.Code;
            page.CustomTabs = product.CustomTabs != null ? ConvertToProductPageCustomTabs(product.CustomTabs.OrderBy(t => t.SortOrder).ToList()) : null;

            if (!string.IsNullOrWhiteSpace(product.Preamble))
            {
                page.Preamble = product.Preamble;
            }

            page.Description = !string.IsNullOrWhiteSpace(product.Description) ? new XhtmlString(product.Description.RemoveStyleAttributeFromStringHtml()) : null;

            page.Thumbnail = product.Thumbnail;
            page.Highlights = product.Highlights != null ? ConvertToProductPageHighlights(product.Highlights) : null;
            page.ApiModifiedTime = product.ModifiedTime;
            page.Links = product.Links != null ? ConvertToProductPageLinks(product.Links) : null;
            page.Image = product.Image;
            page.ImageAlt = product.ImageAltText;
            page.ThumbnailAlt = product.ThumbnailAltText;
            page.BrowserTitle = product.BrowserTitle;
            
            page.ErkPlayIdCode = product.ErkPlay?.Code;
            page.KalturaId = product.ErkPlay?.KalturaId;
            page.ObjectId = product.ErkPlay?.ObjectId;
            page.ThumbUrl = product.ErkPlay?.ThumbUrl;

            // rApp
            ConvertClassificationJsonStringToPageProperties(page, product.Classification);
            
            // Update creation time
            if (!string.IsNullOrWhiteSpace(product.CreationTime))
            {
                page.CreationTime = product.CreationTime;
                if (DateTime.TryParse(product.CreationTime, out var createdDate))
                {
                    page["PageCreated"] = createdDate;
                    page["PageStartPublish"] = createdDate;
                    page["PageSaved"] = createdDate;
                    page["PageChanged"] = createdDate;
                }
            }

            try
            {
                var currentAttempt = 0;
                var pagePublished = false;
                do
                {
                    currentAttempt++;
                    try
                    {
                        page.SetChangedOnPublish = true;
                        createdPage = _contentRepository.Save(page, SaveAction.Publish | SaveAction.ForceCurrentVersion, AccessLevel.NoAccess);

                        //Because we use content ID as a folder name of document, so that with new product, we have to save it into database first and get id to get and download Eridoc
                        page.ContentLink = createdPage;

                        page.Documents = product.Documents != null ? ConvertToProductPageDocuments(page, product.Documents.ToList(), errors) : null;

                        //remove unpublished document
                        _eriDocHelper.CleanUpProductAssetFolder(page);

                        createdPage = _contentRepository.Save(page, SaveAction.Publish | SaveAction.ForceCurrentVersion, AccessLevel.NoAccess);

                        pagePublished = true;
                        importedProducts.Add(page);
                    }
                    catch (InvalidOperationException operationException)
                    {
                        if (currentAttempt == AttemptsToPublish)
                            _logger.Error($"{product.Code} wasn't imported. Exception: {operationException}");
                        else
                            _logger.Debug($"{product.Code} attempt '{currentAttempt}' to publish page");
                    }
                } while (currentAttempt < AttemptsToPublish && !pagePublished);

                if (pagePublished)
                {
                    var message =
                        $"Product Catelog scheduler has imported/updated: '{page.PageName}' with PageID: '{page.PageLink}' and Page Code: '{page.Code}' \n";
                    changeStatus.Invoke(message);
                    importedPages.Enqueue(page.Code);
                    return createdPage;
                }
            }
            catch (ValidationException ve)
            {
                var message = $"{product.Code} wasn't imported.";

                _logger.Error($"{message} Exception: {ve}");
            }
            catch (Exception e)
            {
                var message = $"{product.Code} wasn't imported.";
                errors.Enqueue($"{message} {e.Message}");
                _logger.Error($"{message} Exception: {e}");
            }

            try
            {
                changeStatus.Invoke($"Imported '{importedProducts.Count}' Product pages. Errors: {errors.Count}");
            }
            catch (Exception e)
            {
                _logger.Information($"Scheduler job exception in the OnStatusChanged. Exception: {e}");
            }
            return null;
        }

        public List<ProductPageComponents.Link> ConvertToProductPageLinks(List<Link> links)
        {
            var productLinks = new List<ProductPageComponents.Link>();

            foreach (var link in links)
            {
                var productLink = new ProductPageComponents.Link
                {
                    UrlLink = link.Url,
                    UrlText = link.UrlText
                };

                productLinks.Add(productLink);
            }

            return productLinks;
        }

        public List<ProductPageComponents.Benefit> ConvertToProductPageBenefits(List<Benefit> benefits)
        {
            var productBenefitList = new List<ProductPageComponents.Benefit>();

            foreach (var benefit in benefits)
            {
                var productBenefit = new ProductPageComponents.Benefit
                {
                    Title = benefit.Title,
                    Description = new XhtmlString(benefit.Description.RemoveStyleAttributeFromStringHtml()),
                    SortOrder = benefit.SortOrder
                };

                productBenefitList.Add(productBenefit);
            }

            return productBenefitList;
        }

        public List<ProductPageComponents.CustomTab> ConvertToProductPageCustomTabs(List<CustomTab> tabs)
        {
            var productTabList = new List<ProductPageComponents.CustomTab>();

            foreach (var tab in tabs)
            {
                var productTab = new ProductPageComponents.CustomTab
                {
                    Name = tab.Name,
                    Content = new XhtmlString(tab.Content.RemoveStyleAttributeFromStringHtml()),
                    SortOrder = tab.SortOrder
                };

                productTabList.Add(productTab);
            }

            return productTabList;
        }

        public List<ProductPageComponents.EriDoc> ConvertToProductPageDocuments(ProductPage page, List<EriDoc> documents, ConcurrentQueue<string> errors)
        {
            var productDocumentList = new List<ProductPageComponents.EriDoc>();

            foreach (var doc in documents)
            {
                try
                {
                    var eriDoc = new ProductPageComponents.EriDoc
                    {
                        Description = doc.Description,
                        DocumentNumber = doc.DocumentNumber,
                        DocumentType = doc.DocumentType,
                        Format = doc.Format,
                        ObjectId = doc.ObjectId,
                        Revision = doc.Revision,
                        Size = doc.Size,
                    };

                    eriDoc = _eriDocHelper.GetAndUpdateDocument(page, eriDoc, errors);

                    if (!ContentReference.IsNullOrEmpty(eriDoc.File))
                    {
                        productDocumentList.Add(eriDoc);
                    }
                }
                catch (Exception e)
                {
                    var message = $"Eridoc with document id is {doc.ObjectId} wasn't imported.";
                    _logger.Error($"{message} Exception: {e}");
                    errors.Enqueue(message);
                }
            }

            return productDocumentList;
        }

        public List<ProductPageComponents.Highlight> ConvertToProductPageHighlights(List<Highlight> highlights)
        {
            var productHighlightList = new List<ProductPageComponents.Highlight>();

            foreach (var highlight in highlights)
            {
                var productHighlight = new ProductPageComponents.Highlight
                {
                    Header = highlight.Header,
                    HighlightType = highlight.HighlightTypes != null ? ConvertToProductPageHighlightType(highlight.HighlightTypes) : null,
                    Image = highlight.Image,
                    PreambleText = new XhtmlString(highlight.PreambleText.RemoveStyleAttributeFromStringHtml()),
                    Url = highlight.Url,
                    UrlText = highlight.UrlText
                };

                productHighlightList.Add(productHighlight);
            }

            return productHighlightList;
        }

        public List<ProductPageComponents.HighlightType> ConvertToProductPageHighlightType(List<HighlightType> types)
        {
            var productHighlightTypeList = new List<ProductPageComponents.HighlightType>();

            foreach (var type in types)
            {
                var highlightType = new ProductPageComponents.HighlightType
                {
                    Type = type.Type
                };

                productHighlightTypeList.Add(highlightType);
            }

            return productHighlightTypeList;
        }

        /// <summary>
        /// Convert classification JSON string to page properties
        /// </summary>
        /// <param name="page"></param>
        /// <param name="classificationJsonString"></param>
        public void ConvertClassificationJsonStringToPageProperties(ProductPage page, string classificationJsonString)
        {
            page.Classification = classificationJsonString;
            
            if (string.IsNullOrEmpty(classificationJsonString))
            {
                page.RAppFilterCollection = null;
                return;
            }
            
            try
            {
                var rApp = Newtonsoft.Json.JsonConvert.DeserializeObject<ProductPageComponents.RApp>(classificationJsonString);

                if (rApp == null || rApp.IsNullOrEmpty())
                {
                    page.RAppFilterCollection = null;
                    return;
                };

                var rAppFilters = new List<string>();
                
                foreach (var filter in rApp.RAppFilters)
                {
                    if (string.IsNullOrEmpty(filter.Key)) continue;
                    
                    var incomingFilterValues = filter.Value?.Where(i => !string.IsNullOrEmpty(i)).ToList() ?? [];
                        
                    var rAppFilterBlockList = incomingFilterValues.Select(value => $"{filter.Key}:{value}").ToList();
                        
                    rAppFilters.AddRange(rAppFilterBlockList);
                }
                
                page.RAppFilterCollection = rAppFilters;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error deserializing classification JSON string: {ex.Message}");
            }
        }
        
        public List<KeyValuePair<string, List<string>>> ConvertClassificationJsonStringToKeyValuePairs(string classificationJsonString)
        {
            var keyValuePairs = new List<KeyValuePair<string, List<string>>>();
            
            if (string.IsNullOrWhiteSpace(classificationJsonString))
            {
                return keyValuePairs;
            }
            
            try
            {
                var rApp = Newtonsoft.Json.JsonConvert.DeserializeObject<ProductPageComponents.RApp>(classificationJsonString);

                if (rApp == null || rApp.IsNullOrEmpty()) return keyValuePairs;

                foreach (var rAppRAppFilter in rApp.RAppFilters)
                {
                    var validFilterValues = rAppRAppFilter.Value?.Where(i => !string.IsNullOrEmpty(i)).ToList() ?? [];
                    
                    if (validFilterValues.Any())
                    {
                        keyValuePairs.Add(new KeyValuePair<string, List<string>>(rAppRAppFilter.Key, validFilterValues));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Error deserializing classification JSON string: {ex.Message}");
            }

            return keyValuePairs;
        }
        
        /// <summary>
        /// Perform the post import process (sort order, etc).
        /// </summary>
        /// <param name="productStructure">The product structure.</param>
        /// <param name="allProductPagesInDb">All product pages in the database.</param>
        public void PostImportProcess(List<Product> productStructure, List<ProductPage> allProductPagesInDb)
        {
            foreach (var product in productStructure)
            {
                // Update sort order for sub product pages
                if (product.SubProducts?.Count > 1)
                {
                    // Order the sub product pages
                    // There could be multiple product pages for the same product code
                    var allVersionOfCurrentProduct = allProductPagesInDb.Where(t => string.Equals(t.Code,
                        product.Code, StringComparison.OrdinalIgnoreCase)).ToList();

                    if (allVersionOfCurrentProduct.Any())
                    {
                        foreach (var currentPage in allVersionOfCurrentProduct)
                        {
                            // Reload the variable from DB (as the product page could have been changed from the above operation)
                            if (_contentRepository.TryGet<ProductPage>(currentPage.ContentLink, out var currentPageFromDb))
                            {
                                // Set the child sort order for the current product page to base on sort index
                                if (currentPageFromDb.ChildSortOrder != FilterSortOrder.Index)
                                {
                                    var writable = _contentLocator.CreateWritableClone(currentPageFromDb);
                                    writable.ChildSortOrder = FilterSortOrder.Index;
                                    writable.SetChangedOnPublish = false;
                                    _contentRepository.Save(writable, SaveAction.Patch, AccessLevel.NoAccess);
                                }

                                // Proceed to order child page.
                                var sortIndex = 100;
                                var allChildPages = _contentRepository.GetChildren<ProductPage>(currentPage.ContentLink).ToList();
                                foreach (var childProduct in product.SubProducts)
                                {
                                    var childPage = allChildPages.FirstOrDefault(t => string.Equals(t.Code,
                                        childProduct.Code, StringComparison.OrdinalIgnoreCase));

                                    if (childPage != null)
                                    {
                                        var writable = _contentLocator.CreateWritableClone(childPage);
                                        writable.SortIndex = sortIndex;
                                        writable.SetChangedOnPublish = false;
                                        _contentRepository.Save(writable, SaveAction.Patch, AccessLevel.NoAccess);
                                        sortIndex += 100;
                                    }
                                }
                            }
                        }
                    }
                }

                // Perform recursive iteration on sub products
                if (product.SubProducts != null && product.SubProducts.Any())
                    PostImportProcess(product.SubProducts, allProductPagesInDb);
            }
        }

        /// <summary>Sets the content type tag for all product pages.</summary>
        /// <param name="productPagesWithoutContentType">All product pages in database which don't have content type tag.</param>
        /// <param name="settingsPage">The settings page.</param>
        public void SetContentTypeTag(List<ProductPage> productPagesWithoutContentType, SiteSettingsPage settingsPage)
        {
            // Second phrase is to ensure that this operation is executed only once.
            if (productPagesWithoutContentType?.Count > 0)
            {
                foreach (var productPage in productPagesWithoutContentType)
                {
                    if (productPage.ContentTypeTag != settingsPage?.PortfolioTag)
                    {
                        var writable = _contentLocator.CreateWritableClone(productPage);
                        
                        writable.ContentTypeTag = settingsPage?.PortfolioTag;
                        writable.SetChangedOnPublish = false;
                        
                        _contentRepository.Save(writable, SaveAction.Patch, AccessLevel.NoAccess);
                    }
                }
            }
        }

        /// <summary>
        /// setting up canonical links
        /// </summary>
        /// <param name="allProductPagesInDb">All product pages in the database.</param>
        public void UpdateCanonicalLinks(List<ProductPage> allProductPagesInDb)
        {
            List<string> alreadyUpdatedProductCode = new List<string>();

            var orderedProductPages = allProductPagesInDb.OrderBy(i => i.Code)
                .ThenBy(i => i.ContentLink.ID);

            foreach (var page in orderedProductPages)
            {
                // Find the first parent of the page
                var firstInstance = allProductPagesInDb.FirstOrDefault(t =>
                    string.Equals(t.Code, page.Code, StringComparison.OrdinalIgnoreCase) &&
                    !alreadyUpdatedProductCode.Any(i => i.Equals(page.Code, StringComparison.OrdinalIgnoreCase)) &&
                    ContentReference.IsNullOrEmpty(t.CanonicalLink)) ?? allProductPagesInDb.FirstOrDefault(t =>
                    string.Equals(t.Code, page.Code, StringComparison.OrdinalIgnoreCase) &&
                    !alreadyUpdatedProductCode.Any(i => i.Equals(page.Code, StringComparison.OrdinalIgnoreCase)));

                if (firstInstance != null)
                {
                    // Find other occurrence of the page in the imported list
                    var otherInstances = allProductPagesInDb.Where(t =>
                        t.ContentLink.ID != firstInstance.ContentLink.ID &&
                        string.Equals(t.Code,
                            firstInstance.Code, StringComparison.OrdinalIgnoreCase)).ToList();

                    // Remove canonical link of first instance
                    if (!ContentReference.IsNullOrEmpty(firstInstance.CanonicalLink))
                    {
                        var firstInstanceClone = _contentLocator.CreateWritableClone(firstInstance);
                        if (firstInstanceClone is ProductPage)
                        {
                            firstInstanceClone.CanonicalLink = null;
                            firstInstanceClone.SetChangedOnPublish = false;
                            _contentRepository.Save(firstInstanceClone, SaveAction.Patch, AccessLevel.NoAccess);
                        }
                    }

                    foreach (var instance in otherInstances)
                    {
                        // Load other product instance from DB to avoid it being changed by the second code block (update order)
                        if (_contentRepository.TryGet<ProductPage>(instance.ContentLink, out var otherProductPage))
                        {
                            // Update canonical links for this instance
                            if (otherProductPage.CanonicalLink?.ID != firstInstance.ContentLink.ID)
                            {
                                var writable = _contentLocator.CreateWritableClone(otherProductPage);
                                writable.CanonicalLink = firstInstance.ContentLink;
                                writable.SetChangedOnPublish = false;
                                _contentRepository.Save(writable, SaveAction.Patch, AccessLevel.NoAccess);
                            }
                        }
                    }

                    alreadyUpdatedProductCode.Add(page.Code);
                }
            }
        }
        
        /// <summary>
        /// Check if classification has changed
        /// </summary>
        /// <param name="product">Product data from API</param>
        /// <param name="productPage">Existing product page in system</param>
        /// <returns></returns>
        public bool IsClassificationChanged(Product product, ProductPage productPage)
        {
            // Force re-import when the setting is on, no matter if classification is changed or not,
            // as long as there is a change in product data. This is to cover the scenario that the classification
            // structure has been changed and we need to update all product pages to reflect the change.
            if(_settingRepository.SiteSettings.ForceReImportRAppProducts)
                return true;
            
            if (string.IsNullOrEmpty(product.Classification) && string.IsNullOrEmpty(productPage.Classification))
            {
                return false;
            }

            if (string.IsNullOrEmpty(product.Classification) && !string.IsNullOrEmpty(productPage.Classification))
            {
                return true;
            }

            if (!string.IsNullOrEmpty(product.Classification) && string.IsNullOrEmpty(productPage.Classification))
            {
                return true;
            }

            return !product.Classification.Equals(productPage.Classification, StringComparison.OrdinalIgnoreCase);
        }
    }
}