using System.Collections.Generic;
using System.Linq;
using System.Net;
using EPiServer;
using EPiServer.Core;
using EPiServer.Filters;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using Ericsson.Configuration;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Dds;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.Marketplace.Helpers
{
    public class MarketplaceSearchHelper : IMarketplaceSearchHelper
    {
        private readonly ICompanyVariables _companyVariable;
        private readonly IMarketplaceProductVariables _marketplaceProductVariables;
        private readonly IWebsiteLogger _logger;
        private readonly GeneralConfiguration _generalConfiguration;
        private readonly IPageCriteriaQueryService _pageCriteriaQueryService;
        private const int PAGE_LENGTH = 1000;
        private readonly IContentRepository _contentRepository;
        private readonly IBaseDdsService<ProductCatalogConfig> _ddsService;
        private readonly SiteSettingsPage _siteSettings;

        public MarketplaceSearchHelper(
            ICompanyVariables companyVariable,
            IMarketplaceProductVariables marketplaceProductVariables,
            IWebsiteLogger logger,
            GeneralConfiguration generalConfiguration,
            IPageCriteriaQueryService pageCriteriaQueryService,
            IContentRepository contentRepository,
            IBaseDdsService<ProductCatalogConfig> ddsService)
        {
            _companyVariable = companyVariable;
            _marketplaceProductVariables = marketplaceProductVariables;
            _logger = logger;
            _generalConfiguration = generalConfiguration;
            _pageCriteriaQueryService = pageCriteriaQueryService;
            _contentRepository = contentRepository;
            _ddsService = ddsService;

            //get site settings
            var ddsConfigurations = _ddsService.ListAll().FirstOrDefault();

            if (ddsConfigurations != null)
            {
                _siteSettings = _contentRepository.Get<SiteSettingsPage>(new ContentReference(ddsConfigurations.SiteSettingPageId));
            }
        }

        public CompanyPage GetCompanyPageById(string partnerId)
        {
            if (_siteSettings == null) return null;

            var company = GetCompanyPagesById(_siteSettings.MarketplacePagesContainer, partnerId);
            return company?.FirstOrDefault();
        }

        public List<CompanyPage> GetCompanyPagesById(ContentReference container, string partnerId)
        {
            // Check if the scheduler jobs are configured to use Find search
            if (_generalConfiguration.SchedulerUseFindSearch && !ContentReference.IsNullOrEmpty(container))
            {
                try
                {
                    // If the site is deployed on EPiServer DXC with large Find index capacity, lookup the product pages from the Find index.
                    // It may not be possible to lookup the pages from the database as the Azure Database has low DTU quota
                    IContentResult<CompanyPage> companyPages;
                    var result = new List<CompanyPage>();

                    var skip = 0;

                    var request = SearchClient.Instance.Search<CompanyPage>(Language.None)
                        .Filter(x => x.Ancestors().Match(container.ID.ToString()))
                        .Filter(x => x.Id.Match(partnerId));

                    do
                    {
                        companyPages = request.Skip(skip).Take(PAGE_LENGTH).GetContentResult();
                        skip += PAGE_LENGTH;
                        result.AddRange(companyPages.Select(s => s));
                    } while (companyPages.Count() >= PAGE_LENGTH && result.Count == 0);

                    return result;
                }
                catch (WebException ex)
                {
                    // If Find Service is unavailable => this catch block will fall through to database search operation.
                    _logger.Error(ex, "Find service is unavailable at this moment, Marketplace Search Helper will switch to database search");
                }
            }

            // If the scheduler jobs are not configured to use Find search, use database search
            var criterias = new PropertyCriteriaCollection
            {
                new PropertyCriteria
                {
                    Condition = CompareCondition.Equal,
                    Name = "PageTypeID",
                    Type = PropertyDataType.PageType,
                    Value = _companyVariable.CompanyPageTypeId.ToString(),
                    Required = true,
                },
                new PropertyCriteria
                {
                    Condition = CompareCondition.Equal,
                    Name = "Id",
                    Type = PropertyDataType.String,
                    Value = partnerId,
                    Required = false,
                }
            };

            return _pageCriteriaQueryService.FindAllPagesWithCriteria(container as PageReference, criterias, null, LanguageSelector.AutoDetect()).Cast<CompanyPage>().ToList();
        }

        public List<MarketplaceProductPage> GetProductPagesById(ContentReference container, string id)
        {
            // Check if the scheduler jobs are configured to use Find search
            if (_generalConfiguration.SchedulerUseFindSearch && !ContentReference.IsNullOrEmpty(container))
            {
                try
                {
                    // If the site is deployed on EPiServer DXC with large Find index capacity, lookup the product pages from the Find index.
                    // It may not be possible to lookup the pages from the database as the Azure Database has low DTU quota
                    IContentResult<MarketplaceProductPage> marketplaceProductPages;
                    var result = new List<MarketplaceProductPage>();

                    var skip = 0;

                    var request = SearchClient.Instance.Search<MarketplaceProductPage>(Language.None)
                        .Filter(x => x.Ancestors().Match(container.ID.ToString()))
                        .Filter(x => x.ProductId.Match(id));

                    do
                    {
                        marketplaceProductPages = request.Skip(skip).Take(PAGE_LENGTH).GetContentResult();
                        skip += PAGE_LENGTH;
                        result.AddRange(marketplaceProductPages.Select(s => s));
                    } while (marketplaceProductPages.Count() >= PAGE_LENGTH && result.Count == 0);

                    return result;
                }
                catch (WebException ex)
                {
                    // If Find Service is unavailable => this catch block will fall through to database search operation.
                    _logger.Error(ex, "Find service is unavailable at this moment, Marketplace Search Helper will switch to database search");
                }
            }

            // If the scheduler jobs are not configured to use Find search, use database search
            var criterias = new PropertyCriteriaCollection
            {
                new PropertyCriteria
                {
                    Condition = CompareCondition.Equal,
                    Name = "PageTypeID",
                    Type = PropertyDataType.PageType,
                    Value = _marketplaceProductVariables.MarketplaceProductPageTypeId.ToString(),
                    Required = true
                },
                new PropertyCriteria
                {
                    Condition = CompareCondition.Equal,
                    Name = "ProductId",
                    Type = PropertyDataType.String,
                    Value = id,
                    Required = true
                }
            };

            return _pageCriteriaQueryService.FindAllPagesWithCriteria(container as PageReference, criterias, null, LanguageSelector.AutoDetect()).Cast<MarketplaceProductPage>().ToList();
        }

        public List<MarketplaceProductPage> GetProductPagesByIds(IEnumerable<string> ids)
        {
            IContentResult<MarketplaceProductPage> marketplaceProductPages;
            var result = new List<MarketplaceProductPage>();
            var skip = 0;
            var request = SearchClient.Instance.Search<MarketplaceProductPage>(Language.None)
                .ExcludeDeleted().CurrentlyPublished().FilterOnReadAccess()
                .Filter(x => x.Ancestors().Match(_siteSettings.MarketplacePagesContainer.ID.ToString()))
                .Filter(x => x.ProductId.In(ids));

            do
            {
                marketplaceProductPages = request.Skip(skip).Take(PAGE_LENGTH).GetContentResult();
                skip += PAGE_LENGTH;
                result.AddRange(marketplaceProductPages.Where(s => !s.IsDeleted).Select(s => s));
            } while (marketplaceProductPages.Count() >= PAGE_LENGTH && result.Count < ids.Count());

            return result;
        }

        public MarketplaceProductPage GetProductPageById(string productId)
        {
            if(_siteSettings == null || ContentReference.IsNullOrEmpty(_siteSettings.MarketplacePagesContainer))
                return null;

            return GetProductPagesById(_siteSettings.MarketplacePagesContainer, productId).FirstOrDefault();
        }
    }
}