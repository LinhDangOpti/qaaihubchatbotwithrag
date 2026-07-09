using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Dds;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Dds;

namespace Ericsson.Core.Schedulers.Marketplace
{
    /// <summary>
    /// Represents a scheduled job that imports 'Products' and 'Partners' from the Marketplace.
    /// </summary>
    [ScheduledPlugIn(DisplayName = MarketplaceConstant.ScheduledJobName,
        Description = "Imports 'Products' and 'Partners' from Marketplace.",
        SortIndex = 1, IntervalType = ScheduledIntervalType.Days, IntervalLength = 1, DefaultEnabled = true)]
    public class MarketplaceImportJob : ScheduledJobBase
    {
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly IMarketplaceCompanyImportHelper _marketplaceCompanyImportHelper;
        private readonly IMarketplaceProductImportHelper _marketplaceProductImportHelper;
        private readonly IMarketplaceService _marketplaceService;
        private readonly IContentRepository _contentRepository;
        private readonly IBaseDdsService<ProductCatalogConfig> _ddsService;

        protected ConcurrentQueue<string> CompanyErrors { get; set; }
        protected ConcurrentQueue<string> ProductErrors { get; set; }

        protected ConcurrentQueue<string> CompanyImportedPages { get; set; }
        protected ConcurrentQueue<string> CompanyDeletedPages { get; set; }

        protected ConcurrentQueue<string> ProductImportedPages { get; set; }
        protected ConcurrentQueue<string> ProductDeletedPages { get; set; }

        protected ConcurrentBag<CompanyPage> ImportedCompanyPages { get; set; }
        protected ConcurrentBag<MarketplaceProductPage> ImportedProductPages { get; set; }

        public MarketplaceImportJob(IMarketplaceCompanyImportHelper marketplaceCompanyImportHelper,
            IMarketplaceProductImportHelper marketplaceProductImportHelper,
            IMarketplaceService marketplaceService,
            IContentRepository contentRepository,
            IBaseDdsService<ProductCatalogConfig> ddsService)
        {
            IsStoppable = true;

            _cancellationTokenSource = new CancellationTokenSource();

            _marketplaceCompanyImportHelper = marketplaceCompanyImportHelper;
            _marketplaceProductImportHelper = marketplaceProductImportHelper;
            _marketplaceService = marketplaceService;
            _contentRepository = contentRepository;
            _ddsService = ddsService;

            CompanyErrors = new ConcurrentQueue<string>();
            CompanyImportedPages = new ConcurrentQueue<string>();
            CompanyDeletedPages = new ConcurrentQueue<string>();

            ProductErrors = new ConcurrentQueue<string>();
            ProductImportedPages = new ConcurrentQueue<string>();
            ProductDeletedPages = new ConcurrentQueue<string>();

            ImportedCompanyPages = new ConcurrentBag<CompanyPage>();
            ImportedProductPages = new ConcurrentBag<MarketplaceProductPage>();
        }

        public override string Execute()
        {
            OnStatusChanged("Starting marketplace import execution");

            var sw = new Stopwatch();
            sw.Start();

            var ddsConfigurations = _ddsService.ListAll().FirstOrDefault();

            if (ddsConfigurations == null)
            {
                return "Settings page is not set in admin product catalog configuration. Please contact Administrator.";
            }

            var siteSettings = _contentRepository.Get<SiteSettingsPage>(new ContentReference(ddsConfigurations.SiteSettingPageId));

            if (siteSettings == null)
            {
                return "Unable to retrieve Site settings";
            }

            /*In some cases, we need to cleanup all data and start from beginning. By selecting 'Force update' option in site setting
             it will delete all data in custom tables and import everything again.*/
            if (siteSettings.ForceUpdateMarketplaceImportJob)
            {
                _marketplaceService.ResetMarketplace();
            }

            //Partners are used in product page. So, we need to import partners first
            _marketplaceCompanyImportHelper.ImportFromMarketplace(_cancellationTokenSource,
                OnStatusChanged, CompanyImportedPages, CompanyErrors, CompanyDeletedPages, ImportedCompanyPages, siteSettings);

            //import products
            _marketplaceProductImportHelper.ImportFromMarketplace(_cancellationTokenSource,
                OnStatusChanged, ProductImportedPages, ProductErrors, ProductDeletedPages, ImportedProductPages, siteSettings);

            sw.Stop();

            if (!_cancellationTokenSource.IsCancellationRequested)
            {
                OnStatusChanged("Import marketplace was completed.");
            }

            var resultMessage = GetJobResultMessage();

            if (CompanyErrors.Count > 0 || ProductErrors.Count > 0)
            {
                throw new Exception(resultMessage);
            }

            return resultMessage;
        }

        public override void Stop()
        {
            OnStatusChanged("Product catalog import execution was cancelled.");
            _cancellationTokenSource.Cancel();
            base.Stop();
        }

        protected string GetJobResultMessage()
        {
            var companyDeletedPages = CompanyDeletedPages.Count > 0 ? string.Join(", ", CompanyDeletedPages) : "none";

            var productDeletedPages = ProductDeletedPages.Count > 0 ? string.Join(", ", ProductDeletedPages) : "none";

            var commonMessage = $"{Environment.MachineName} - COMPANY: [Imported pages: {CompanyImportedPages.Count}; Errors: {CompanyErrors.Count}; Deleted pages: '{companyDeletedPages}']";
            commonMessage += $" *** PRODUCT: [Imported pages: {ProductImportedPages.Count}; Errors: {ProductErrors.Count}; Deleted pages: '{productDeletedPages}']";

            return CompanyErrors.Count == 0 && ProductErrors.Count == 0
                ? commonMessage
                : $"{commonMessage} \nErrors: <pre>- {string.Join("\n- ", CompanyErrors)} {string.Join("\n- ", ProductErrors)}</pre>";
        }
    }
}