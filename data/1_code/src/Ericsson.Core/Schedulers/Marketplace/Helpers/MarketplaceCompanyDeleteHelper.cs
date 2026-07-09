using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Security;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
namespace Ericsson.Core.Schedulers.Marketplace.Helpers
{
    public class MarketplaceCompanyDeleteHelper : IMarketplaceCompanyDeleteHelper
    {
        private readonly IMarketplaceSearchHelper _marketplaceSearchHelper;
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _logger;
        private readonly IMarketplaceService _marketplaceService;

        public MarketplaceCompanyDeleteHelper(IMarketplaceSearchHelper marketplaceSearchHelper, 
            IContentRepository contentRepository,
            IWebsiteLogger logger,
            IMarketplaceService marketplaceService)
        {
            _marketplaceSearchHelper = marketplaceSearchHelper;
            _contentRepository = contentRepository;
            _logger = logger;
            _marketplaceService = marketplaceService;
        }

        public void DeleteInactiveCompanyPages(List<Partner> partners, ContentReference partnerContainer, ConcurrentQueue<string> deletedPages,
            ConcurrentQueue<string> errors)
        {
            var deletingPartnerNameList = new List<string>();

            foreach (var partner in partners)
            {
                try
                {
                    var existingPageInDb = _marketplaceSearchHelper.GetCompanyPagesById(partnerContainer, partner.PartnerId).FirstOrDefault();

                    if (existingPageInDb != null)
                    {
                        deletingPartnerNameList.Add(existingPageInDb.Title);

                        deletedPages.Enqueue(existingPageInDb.PageName);

                        _contentRepository.Delete(existingPageInDb.ContentLink, true, AccessLevel.NoAccess);
                    }
                }
                catch (Exception ex)
                {
                    var message = $"{ex.Message} Error occurred while deleting page - {partner.Name}";
                    _logger.Error(message);
                    errors.Enqueue(message);
                }
            }

            //delete existing records in custom db table: MarketplaceFeature, MarketplaceFeatureValue & MarketplaceProductFeatureValue
            if (deletingPartnerNameList.Any())
            {
                _marketplaceService.DeleteMarketplaceFeatureValues(deletingPartnerNameList);
            }
        }
    }
}