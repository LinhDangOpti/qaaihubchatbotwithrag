using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
using MarketplaceProductFeature = Ericsson.Core.Models.Properties.PropertyLists.MarketplaceProductFeatures.MarketplaceProductFeature;

namespace Ericsson.Core.Schedulers.Marketplace.Helpers
{
    public class MarketplaceProductImportHelper : IMarketplaceProductImportHelper
    {
        private readonly IWebsiteLogger _logger;
        private readonly IContentRepository _contentRepository;
        private readonly IMarketplaceHelper _marketplaceHelper;
        private readonly IMarketplaceSearchHelper _marketplaceSearchHelper;
        private readonly IMarketplaceService _marketplaceService;
        private readonly IMarketplaceProductDeleteHelper _marketplaceProductDeleteHelper;
        private readonly IMarketplaceBadgeService _badgeService;
        private readonly IScheduledJobService _scheduledJobService;

        private readonly int _defaultPageSize = 20;
        private const int AttemptsToPublish = 5;

        public MarketplaceProductImportHelper(IWebsiteLogger logger,
            IContentRepository contentRepository,
            IMarketplaceHelper marketplaceHelper,
            IMarketplaceSearchHelper marketplaceSearchHelper,
            IMarketplaceService marketplaceService,
            IMarketplaceProductDeleteHelper marketplaceProductDeleteHelper,
            IMarketplaceBadgeService badgeService, 
            IScheduledJobService scheduledJobService)
        {
            _logger = logger;
            _contentRepository = contentRepository;
            _marketplaceHelper = marketplaceHelper;
            _marketplaceSearchHelper = marketplaceSearchHelper;
            _marketplaceService = marketplaceService;
            _marketplaceProductDeleteHelper = marketplaceProductDeleteHelper;
            _badgeService = badgeService;
            _scheduledJobService = scheduledJobService;
        }

        public void ImportFromMarketplace(CancellationTokenSource cancellationTokenSource, Action<string> onStatusChanged,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<MarketplaceProductPage> importedProductPages, SiteSettingsPage siteSettings)
        {
            try
            {
                // Execute the code under Service Account principal
                var userImpersonation = ServiceLocator.Current.GetInstance<IUserImpersonation>();
                var servicePrincipal = userImpersonation.CreatePrincipal(Global.Principals.ServiceAccount);
                Thread.CurrentPrincipal = servicePrincipal;

                var productsContainerPage = siteSettings.MarketplaceListingPage;

                if (productsContainerPage == null)
                {
                    var message = "Marketplace listing page is not set in site settings page.";
                    _logger.Error(message);
                    errors.Enqueue(message);
                    return;
                }

                int pageNumber = 0;
                PaginationData paginationData;

                var lastExecution = _scheduledJobService.GetLastExecutionTimeAsync(MarketplaceConstant.ScheduledJobName).Result;

                //Get data from a specific date in site setting
                if (!string.IsNullOrEmpty(siteSettings.MarketplaceModifiedFrom))
                {
                    DateTime.TryParse(siteSettings.MarketplaceModifiedFrom, out lastExecution);
                }

                do
                {
                    var response = _marketplaceHelper.ReadProductList(lastExecution, pageNumber, _defaultPageSize).GetAwaiter().GetResult();

                    paginationData = response?.PaginationData;
                    var approvedProducts = response?.Products.Where(i => i.ApprovalStatus.Equals(MarketplaceProductApprovalStatusConstant.Approved, StringComparison.OrdinalIgnoreCase)).ToList();
                    var deletedProducts = response?.Products.Except(approvedProducts).ToList();

                    if (approvedProducts?.Count > 0)
                    {
                        var productPagesUpdated = new ConcurrentQueue<string>();

                        //insert & update approved products
                        if (approvedProducts.Any())
                        {
                            foreach (var product in approvedProducts)
                            {
                                try
                                {
                                    //create and update page
                                    var updatedContentReference = CreateAndUpdateMarketplaceProductPage(product, productsContainerPage,
                                        cancellationTokenSource.Token, importedPages, errors, onStatusChanged, productPagesUpdated, importedProductPages, siteSettings.ForceUpdateMarketplaceImportJob, out var isPageUpdated);

                                    if (isPageUpdated)
                                    {
                                        var updatedPage = _contentRepository.Get<MarketplaceProductPage>(updatedContentReference);

                                        //Save product features to custom database tables
                                        _marketplaceService.UpdateProductFeature((MarketplaceProductPage)updatedPage.CreateWritableClone(), product, _badgeService.GetAllBadges());
                                    }
                                }
                                catch (Exception e)
                                {
                                    _logger.Error(e.Message);
                                }
                                
                            }
                        }

                        //remove un-approved product completely in CMS and database tables
                        if (deletedProducts.Any())
                        {
                            _marketplaceProductDeleteHelper.DeleteUnApprovedProducts(deletedProducts, productsContainerPage, deletedPages, errors);
                        }

                        pageNumber++;
                    }

                } while (pageNumber < paginationData?.NumberOfPages);

            }
            catch (Exception ex)
            {
                var message = $"Error occurred while importing marketplace products - '{ex.Message}'";
                _logger.Error(message);
                errors.Enqueue(message);
            }
        }

        #region Private methods

        private ContentReference CreateAndUpdateMarketplaceProductPage(MarketplaceProduct marketplaceProduct, ContentReference marketplaceProductContainer,
            CancellationToken cancellationToken,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<MarketplaceProductPage> importedMarketplaceProducts, bool forceUpdate, out bool isPageUpdated)
        {
            isPageUpdated = false;
            
            // Periodically check for cancel signal
            if (cancellationToken.IsCancellationRequested)
                return null;

            var productChecksum = _marketplaceHelper.CreateChecksumFromObject(marketplaceProduct);

            var productPageFromDb = _marketplaceSearchHelper.GetProductPagesById(marketplaceProductContainer, marketplaceProduct.ProductId).FirstOrDefault();

            if (productPageFromDb == null)
            {
                var companyPage = _contentRepository.GetDefault<MarketplaceProductPage>(marketplaceProductContainer);

                isPageUpdated = true;

                return CreateAndUpdateProductPage(marketplaceProduct, productChecksum, companyPage, false,
                    cancellationToken, importedPages, errors, changeStatus, updatedPages, importedMarketplaceProducts);
            }
            else
            {
                // Periodically check for cancel signal
                if (cancellationToken.IsCancellationRequested)
                    return null;

                //Skip the partner if it has not been updated.
                if (productPageFromDb.Checksum == productChecksum && !forceUpdate)
                {
                    return productPageFromDb.ContentLink;
                }

                var productPage = (MarketplaceProductPage)_contentRepository.Get<MarketplaceProductPage>(productPageFromDb.ContentLink).CreateWritableClone();

                updatedPages.Enqueue($"{productPageFromDb.ContentLink.ID}");

                isPageUpdated = true;

                return CreateAndUpdateProductPage(marketplaceProduct, productChecksum, productPage, true,
                    cancellationToken, importedPages, errors, changeStatus, updatedPages, importedMarketplaceProducts);
            }
        }

        private ContentReference CreateAndUpdateProductPage(MarketplaceProduct product, string productChecksum,
            MarketplaceProductPage page, bool pageExistsInDb,
            CancellationToken cancellationToken,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<MarketplaceProductPage> importedProducts)
        {
            var createdPage = new ContentReference();

            if (!string.IsNullOrWhiteSpace(product.Description))
            {
                page.MetaDescription = product.Description;
                page.Description = new XhtmlString(product.Description);
            }

            page.PageName = page.MetaTitle = page.Heading = product.ProductId;

            if (!pageExistsInDb)
            {
                page.ContentGuid = Guid.NewGuid();
            }

            page.DescriptionHtml = !string.IsNullOrWhiteSpace(product.DescriptionHtml) ? new XhtmlString(product.DescriptionHtml) : new XhtmlString(product.Description);
            page.ProductId = product.ProductId;
            page.QuoteEmail = product.QuoteEmail;
            page.ProductName = product.ProductName;
            page.Thumbnail = product.Image.Any() ? new Url(product.Image.First().Url) : null;
            page.SimilarProducts = product.SimilarProducts.FirstOrDefault()?.Products?.Select(x => x.Id).ToList() ?? new List<string>();
            page.BadgeIds = product.Badge.Select(x => x.BadgeId).ToList();
            page.Ean = product.Ean;
            page.PurchasesPageUrl = product.PurchasesPageUrl;
            page.CreatedTime = product.CreationTime;
            page.ModifiedTime = product.ModifiedTime;
            page.DataSheet = product.DataSheet.Any() ? product.DataSheet.First().Url : null;
            page.BuyNow = product.BuyNow;

            if (!string.IsNullOrWhiteSpace(product.AdditionalInfo))
            {
                page.AdditionalInformation = new XhtmlString(product.AdditionalInfo);
            }

            if (page.BadgeIds != null && page.BadgeIds.Any())
            {
                page.Weight = _badgeService.CalculateTotalWeight(page.BadgeIds);
            }

            CompanyInformationResponseModel companyInfo = product.CompanyInformation.FirstOrDefault();

            if (companyInfo != null)
            {
                page.CompanyId = companyInfo.Id;
                page.CompanyName = companyInfo.Name;
            }
            else
            {
                page.CompanyId = null;
                page.CompanyName = null;
            }

            UpdateProductFeatures(page, product);

            UpdateProductInformation(page, product);

            page.Checksum = productChecksum;

            // Update creation time
            if (!string.IsNullOrWhiteSpace(product.CreationTime))
            {
                if (DateTime.TryParse(product.CreationTime, out var createdDate))
                {
                    page["PageCreated"] = createdDate;
                    page["PageStartPublish"] = createdDate;
                    page["PageSaved"] = createdDate;
                    page["PageChanged"] = createdDate;
                }
            }

            if (page.ContentLink.ID == default)
            {
                page.URLSegment = page.PageName.StripSpecialCharacters().ToLower()
                    .Replace("_", "-")
                    .Replace(" ", "-");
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
                        pagePublished = true;
                        importedProducts.Add(page);
                    }
                    catch (InvalidOperationException operationException)
                    {
                        if (currentAttempt == AttemptsToPublish)
                            _logger.Error($"{product.ProductId} wasn't imported. Exception: {operationException}");
                        else
                            _logger.Debug($"{product.ProductId} attempt '{currentAttempt}' to publish page");
                    }
                } while (currentAttempt < AttemptsToPublish && !pagePublished);

                if (pagePublished)
                {
                    var message =
                        $"Marketplace scheduler has imported/updated product: '{page.PageName}' with PageID: '{page.PageLink}' and product Id: '{page.ProductId}' \n";
                    changeStatus.Invoke(message);
                    importedPages.Enqueue(message);
                    _logger.Debug(message);
                    return createdPage;
                }
            }
            catch (ValidationException ve)
            {
                var message = $"{product.ProductId} wasn't imported.";

                _logger.Error($"{message} Exception: {ve}");
            }
            catch (Exception e)
            {
                var message = $"{product.ProductId} wasn't imported.";
                errors.Enqueue($"{message} {e.Message}");
                _logger.Error($"{message} Exception: {e}");
            }

            try
            {
                changeStatus.Invoke($"Imported '{importedProducts.Count}' product pages. Errors: {errors.Count}");
            }
            catch (Exception e)
            {
                _logger.Information($"Scheduler job exception in the OnStatusChanged. Exception: {e}");
            }

            return null;
        }

        /// <summary>
        /// Convert product features from API to product features in page
        /// </summary>
        /// <param name="page"></param>
        /// <param name="product"></param>
        private void UpdateProductFeatures(MarketplaceProductPage page, MarketplaceProduct product)
        {
            if (product.ProductFeatures != null && product.ProductFeatures.Any() &&
                product.ProductFeatures[0].OtherFeatures != null &&
                product.ProductFeatures[0].OtherFeatures.Any())
            {
                var tmpFeatureList = new List<MarketplaceProductFeature>();

                foreach (var feature in product.ProductFeatures[0].OtherFeatures)
                {
                    var pageFeatures = new List<MarketplaceProductFeature>();

                    if (feature.FeatureAttributes != null && feature.FeatureAttributes.Any())
                    {
                        foreach (var attribute in feature.FeatureAttributes)
                        {
                            List<string> segments = null;

                            if (attribute.Value.Contains(";"))
                            {
                                segments = attribute.Value.Split(';').ToList();
                            }

                            if (segments != null && segments.Any())
                            {
                                foreach (var item in segments)
                                {
                                    pageFeatures.Add(new MarketplaceProductFeature
                                    {
                                        Name = feature.Name.Trim(),
                                        Value = item.Trim()
                                    });
                                }
                            }
                            else
                            {
                                pageFeatures.Add(new MarketplaceProductFeature
                                {
                                    Name = feature.Name.Trim(),
                                    Value = attribute.Value.Trim()
                                });
                            }
                        }
                    }

                    tmpFeatureList.AddRange(pageFeatures);
                }

                if (tmpFeatureList.Any())
                {
                    //clear all existing value
                    page.ProductFeatures = new List<MarketplaceProductFeature>();
                    page.ProductFeatures = tmpFeatureList;
                }
            }
        }

        private void UpdateProductInformation(MarketplaceProductPage page, MarketplaceProduct product)
        {
            if (product.ProductFeatures != null && product.ProductFeatures.Any() &&
                product.ProductFeatures[0].ProductInformation != null &&
                product.ProductFeatures[0].ProductInformation.Any())
            {
                var tmpFeatureList = new List<MarketplaceProductFeature>();

                foreach (var info in product.ProductFeatures[0].ProductInformation)
                {
                    foreach (var feature in info.FeatureValues)
                    {
                        tmpFeatureList.Add(new MarketplaceProductFeature
                        {
                            Name = feature.Id,
                            Value = feature.Value.Trim()
                        });
                    }
                }

                if (tmpFeatureList.Any())
                {
                    //clear all existing value
                    page.ProductInformation = new List<MarketplaceProductFeature>();
                    page.ProductInformation = tmpFeatureList;
                }
            }
        }

        #endregion
    }
}