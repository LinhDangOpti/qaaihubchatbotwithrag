using EPiServer;
using EPiServer.Core;
using EPiServer.Filters;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using Ericsson.Configuration;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Ericsson.Core.Schedulers.ProductCatalog.Helper
{
    /// <summary>
    /// Helper to search product from API
    /// </summary>
    public class ProductSearchHelper : IProductSearchHelper
    {
        private readonly IProductVariables _variable;
        private readonly IWebsiteLogger _logger;
        private readonly IPageCriteriaQueryService _pageCriteriaQueryService;
        private readonly GeneralConfiguration _generalConfiguration;
        private readonly IContentRepository _contentRepository;

        public ProductSearchHelper(IProductVariables variable, IWebsiteLogger logger, 
            IPageCriteriaQueryService pageCriteriaQueryService,
            GeneralConfiguration generalConfiguration, IContentRepository contentRepository)
        {
            _variable = variable;
            _logger = logger;
            _pageCriteriaQueryService = pageCriteriaQueryService;
            _generalConfiguration = generalConfiguration;
            _contentRepository = contentRepository;
        }

        public List<ProductPage> GetAllProductPages(ContentReference container)
        {
            // Product search cannot use find search because of the massive number of updates would flood Find index during PCAT job execution.
            var criteriaCollection = new PropertyCriteriaCollection
            {
                new()
                {
                    Condition = CompareCondition.Equal,
                    Name = "PageTypeID",
                    Type = PropertyDataType.PageType,
                    Value = _variable.ProductPageTypeId.ToString(),
                    Required = true
                }
            };

            return _pageCriteriaQueryService.FindAllPagesWithCriteria(container as PageReference, criteriaCollection, null, LanguageSelector.AutoDetect()).Cast<ProductPage>().ToList();
        }

        public ProductPage GetProductPageByCode(ContentReference container, string productCode)
        {
            // Check if the scheduler jobs are configured to use Find search
            if (_generalConfiguration.SchedulerUseFindSearch)
            {
                try
                {
                    // If the site is deployed on EPiServer DXC with large Find index capacity, lookup the product pages from the Find index.
                    // It may not be possible to lookup the pages from the database as the Azure Database has low DTU quota
                    IContentResult<ProductPage> productPages;
                    var result = new List<ProductPage>();

                    var skip = 0;
                    var pageLength = 1000;

                    var request = SearchClient.Instance.Search<ProductPage>(Language.None)
                        .Filter(x => x.Ancestors().Match(container.ID.ToString()))
                        .Filter(x => x.Code.Match(productCode));

                    do
                    {
                        productPages = request.Skip(skip).Take(pageLength).GetContentResult();
                        skip += pageLength;
                        result.AddRange(productPages.Select(s => s));
                    } while (productPages.Count() >= pageLength);

                    return result.Any() ? _contentRepository.Get<ProductPage>(result.First().ContentLink) : null;
                }
                catch (WebException ex)
                {
                    // If Find Service is unavailable => this catch block will fall through to database search operation.
                    _logger.Error(ex, "Find service is unavailable at this moment, Product Search Helper will switch to database search");
                }
            }

            // If the scheduler jobs are not configured to use Find search, use database search
            var criteriaCollection = new PropertyCriteriaCollection
            {
                new()
                {
                    Condition = CompareCondition.Equal,
                    Name = "PageTypeID",
                    Type = PropertyDataType.PageType,
                    Value = _variable.ProductPageTypeId.ToString(),
                    Required = true
                },
                new()
                {
                    Condition = CompareCondition.Equal,
                    Name = "Code",
                    Type = PropertyDataType.String,
                    Value = productCode,
                    Required = true
                }
            };

            return _pageCriteriaQueryService
                .FindAllPagesWithCriteria(container as PageReference, criteriaCollection, null, LanguageSelector.AutoDetect())
                .Cast<ProductPage>()
                .FirstOrDefault();
        }
    }
}
