using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.Marketplace.Helpers
{
    public class CategoryImportHelper : ICategoryImportHelper
    {
        private readonly IWebsiteLogger _logger;
        private readonly IMarketplaceHelper _marketplaceHelper;
        private readonly IScheduledJobService _scheduledJobService;

        private readonly int _defaultPageSize = 20;

        public CategoryImportHelper(
            IWebsiteLogger logger,
            IMarketplaceHelper marketplaceHelper, 
            IScheduledJobService scheduledJobService)
        {
            _logger = logger;
            _marketplaceHelper = marketplaceHelper;
            _scheduledJobService = scheduledJobService;
        }

        public IList<MarketplaceCategory> ImportFromMarketplace(CancellationTokenSource cancellationTokenSource, 
            Action<string> onStatusChanged, 
            ConcurrentQueue<string> errors)
        {
            var output = new List<MarketplaceCategory>();

            try
            {
                // Execute the code under Service Account principal
                var userImpersonation = ServiceLocator.Current.GetInstance<IUserImpersonation>();
                var servicePrincipal = userImpersonation.CreatePrincipal(Global.Principals.ServiceAccount);
                Thread.CurrentPrincipal = servicePrincipal;

                var pageNumber = 0;
                PaginationData paginationData;

                var lastExecution = _scheduledJobService.GetLastExecutionTimeAsync(MarketplaceConstant.ScheduledJobName).Result;

                do
                {
                    var response = _marketplaceHelper.ReadCategoryList(lastExecution, pageNumber, _defaultPageSize).GetAwaiter().GetResult();

                    paginationData = response?.PaginationData;
                    var categories = response?.Categories;

                    if (categories == null || categories.Count <= 0)
                    {
                        errors.Enqueue("Marketplace category list is empty");
                        return output;
                    }

                    output.AddRange(categories);

                    pageNumber++;

                } while (pageNumber < paginationData?.NumberOfPages);
            }
            catch (Exception ex)
            {
                var message = $"Error occurred while fetching categories - '{ex.Message}'";
                _logger.Error(message);
                errors.Enqueue(message);
            }

            return output;
        }

    }
}