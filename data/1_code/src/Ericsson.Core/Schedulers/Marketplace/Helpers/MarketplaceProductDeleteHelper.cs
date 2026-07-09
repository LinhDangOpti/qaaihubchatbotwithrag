using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Security;
using Ericsson.Core.Business;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.Marketplace.Helpers
{
    public class MarketplaceProductDeleteHelper : IMarketplaceProductDeleteHelper
    {
        private readonly IWebsiteLogger _logger;
        private readonly ContentLocator _contentLocator;
        private readonly IMarketplaceSearchHelper _marketplaceSearchHelper;
        private readonly IContentRepository _contentRepository;
        private readonly IMarketplaceService _marketplaceService;

        public MarketplaceProductDeleteHelper(IWebsiteLogger logger, 
            ContentLocator contentLocator, 
            IMarketplaceSearchHelper marketplaceSearchHelper, 
            IContentRepository contentRepository,
            IMarketplaceService marketplaceService)
        {
            _logger = logger;
            _contentLocator = contentLocator;
            _marketplaceSearchHelper = marketplaceSearchHelper;
            _contentRepository = contentRepository;
            _marketplaceService = marketplaceService;
        }

        public void DeleteUnApprovedProducts(List<MarketplaceProduct> unapprovedProducts, ContentReference pageContainer, ConcurrentQueue<string> deletedPages,
            ConcurrentQueue<string> errors)
        {
            string pageName = string.Empty;

            try
            {
                var deletingProductIds = unapprovedProducts.Select(i => i.ProductId).ToList();

                var existingPages = _marketplaceSearchHelper.GetProductPagesByIds(deletingProductIds);

                foreach (var page in existingPages)
                {
                    pageName = page.Name;

                    try
                    {
                        //delete pages
                        _contentRepository.Delete(page.ContentLink, true, AccessLevel.NoAccess);
                    }
                    catch (ContentNotFoundException ex)
                    {
                        var message = $"{ex.Message} Page not found for deletion - {pageName}";
                        _logger.Error(message);
                        errors.Enqueue(message);
                    }

                    deletedPages.Enqueue(pageName);
                }

                //delete records in custom database tables: MarketplaceProductFeatureValue & MarketplaceFeatureValue
                _marketplaceService.DeleteMarketplaceProducts(existingPages.Select(i => i.ContentLink.ID).ToList());
            }
            catch (Exception ex)
            {
                var message = $"{ex.Message} Error occurred while deleting page - {pageName}";
                _logger.Error(message);
                errors.Enqueue(message);
            }
        }
    }
}