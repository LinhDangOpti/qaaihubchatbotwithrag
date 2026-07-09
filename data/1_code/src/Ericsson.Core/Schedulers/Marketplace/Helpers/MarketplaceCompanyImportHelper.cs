using System;
using System.Collections.Concurrent;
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
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.Marketplace.Helpers
{
    public class MarketplaceCompanyImportHelper : IMarketplaceCompanyImportHelper
    {
        private readonly IWebsiteLogger _logger;
        private readonly IContentRepository _contentRepository;
        private readonly IMarketplaceHelper _marketplaceHelper;
        private readonly IMarketplaceSearchHelper _marketplaceSearchHelper;
        private readonly IMarketplaceCompanyDeleteHelper _companyDeleteHelper;
        private readonly IScheduledJobService _scheduledJobService;

        private readonly int _defaultPageSize = 20;
        private const int AttemptsToPublish = 5;

        public MarketplaceCompanyImportHelper(IWebsiteLogger logger, 
            IContentRepository contentRepository, 
            IMarketplaceHelper marketplaceHelper,
            IMarketplaceSearchHelper marketplaceSearchHelper,
            IMarketplaceCompanyDeleteHelper companyDeleteHelper, 
            IScheduledJobService scheduledJobService)
        {
            _logger = logger;
            _contentRepository = contentRepository;
            _marketplaceHelper = marketplaceHelper;
            _marketplaceSearchHelper = marketplaceSearchHelper;
            _companyDeleteHelper = companyDeleteHelper;
            _scheduledJobService = scheduledJobService;
        }

        public void ImportFromMarketplace(CancellationTokenSource cancellationTokenSource, Action<string> onStatusChanged,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<CompanyPage> importedCompanyPages, SiteSettingsPage siteSettings)
        {
            try
            {
                // Execute the code under Service Account principal
                var userImpersonation = ServiceLocator.Current.GetInstance<IUserImpersonation>();
                var servicePrincipal = userImpersonation.CreatePrincipal(Global.Principals.ServiceAccount);
                Thread.CurrentPrincipal = servicePrincipal;

                var marketplacePagesContainer = siteSettings.MarketplacePagesContainer;

                if (marketplacePagesContainer == null)
                {
                    var message = "Marketplace page container is not set in site settings page.";
                    _logger.Error(message);
                    errors.Enqueue(message);
                    return;
                }

                var partnerContainerPage = _marketplaceHelper.CreatePlaceholderContainerPage(marketplacePagesContainer, MarketplaceConstant.PartnerContainerName);

                var pageNumber = 0;
                PaginationData paginationData;

                var lastExecution = _scheduledJobService.GetLastExecutionTimeAsync(MarketplaceConstant.ScheduledJobName).Result;

                //Get data from a specific date in site setting
                if (!string.IsNullOrEmpty(siteSettings.MarketplaceModifiedFrom))
                {
                    DateTime.TryParse(siteSettings.MarketplaceModifiedFrom, out lastExecution);
                }

                do
                {
                    var response = _marketplaceHelper.ReadPartnerList(lastExecution, pageNumber, _defaultPageSize).GetAwaiter().GetResult();

                    paginationData = response?.PaginationData;
                    var partners = response?.Partners;

                    if (partners?.Count > 0)
                    {
                        var companyPagesUpdated = new ConcurrentQueue<string>();

                        var activePartners = partners.Where(i => i.ActiveFlag).ToList();
                        var inActivePartners = partners.Where(i => !i.ActiveFlag).ToList();

                        //Create or update company pages in CMS
                        foreach (var partner in activePartners)
                        {
                            CreateAndUpdateCompanyPage(partner, partnerContainerPage,
                                cancellationTokenSource.Token, importedPages, errors, onStatusChanged, companyPagesUpdated, importedCompanyPages);
                        }

                        //Delete all existing pages in CMS and database custom tables
                        _companyDeleteHelper.DeleteInactiveCompanyPages(inActivePartners, partnerContainerPage, deletedPages, errors);

                        pageNumber++;
                    }

                } while (pageNumber < paginationData?.NumberOfPages);

            }
            catch (Exception ex)
            {
                var message = $"Error occurred while importing partners - '{ex.Message}'";
                _logger.Error(message);
                errors.Enqueue(message);
            }
        }

        #region Private methods

        /// <summary>
        /// Compare company page is existing or updated.
        /// </summary>
        private ContentReference CreateAndUpdateCompanyPage(Partner partner, ContentReference partnerContainer, CancellationToken cancellationToken,
        ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<CompanyPage> importedCompanies)
        {
            // Periodically check for cancel signal
            if (cancellationToken.IsCancellationRequested)
                return null;

            var companyChecksum = _marketplaceHelper.CreateChecksumFromObject(partner);

            var companyPageFromDb = _marketplaceSearchHelper.GetCompanyPagesById(partnerContainer, partner.PartnerId).FirstOrDefault();

            if (companyPageFromDb == null)
            {
                var companyPage = _contentRepository.GetDefault<CompanyPage>(partnerContainer);

                return CreateAndUpdateCompanyPage(partner, companyChecksum, companyPage, false,
                    cancellationToken, importedPages, errors, changeStatus, updatedPages, importedCompanies);
            }
            else
            {
                // Periodically check for cancel signal
                if (cancellationToken.IsCancellationRequested)
                    return null;

                //Skip the partner if it has not been updated.
                if (companyPageFromDb.Checksum == companyChecksum)
                {
                    return companyPageFromDb.ContentLink;
                }

                var companyPage = (CompanyPage) _contentRepository.Get<CompanyPage>(companyPageFromDb.ContentLink).CreateWritableClone();

                updatedPages.Enqueue($"{companyPageFromDb.ContentLink.ID}");

                return CreateAndUpdateCompanyPage(partner, companyChecksum, companyPage, true,
                    cancellationToken, importedPages, errors, changeStatus, updatedPages, importedCompanies);
            }
        }

        /// <summary>
        /// Create or update company page data in database
        /// </summary>
        private ContentReference CreateAndUpdateCompanyPage(Partner partner, string companyChecksum,
            CompanyPage page, bool pageExistsInDb,
            CancellationToken cancellationToken,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<CompanyPage> importedCompanies)
        {
            var createdPage = new ContentReference();

            if (!string.IsNullOrWhiteSpace(partner.CompanyStatement))
            {
                page.MetaDescription = partner.CompanyStatement;
            }

            page.PageName = page.Title = page.MetaTitle = partner.Name;

            if (!pageExistsInDb)
            {
                page.ContentGuid = Guid.NewGuid();
            }

            page.Statement = !string.IsNullOrWhiteSpace(partner.CompanyStatement) ? new XhtmlString(partner.CompanyStatement) : null;
            page.Id = partner.PartnerId;
            page.Link = partner.CompanyLink;
            page.Logo = partner.CompanyLogo;
            page.MainContact = partner.MainContact;
            page.MainContactEmail = partner.MainContactEmail;
            page.MarketingContact = partner.MarketingContact;
            page.MarketingContactEmail = partner.MarketingContactEmail;
            page.CreatedTime = partner.CreatedTime;
            page.ModifiedTime = partner.ModifiedTime;

            if (partner.Badges != null && partner.Badges.Any())
            {
                page.BadgeIds = partner.Badges.Select(i => i.BadgeId).ToList();
            }

            page.Checksum = companyChecksum;

            // Update creation time
            if (!string.IsNullOrWhiteSpace(partner.CreatedTime))
            {
                if (DateTime.TryParse(partner.CreatedTime, out var createdDate))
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
                        importedCompanies.Add(page);
                    }
                    catch (InvalidOperationException operationException)
                    {
                        if (currentAttempt == AttemptsToPublish)
                            _logger.Error($"{partner.PartnerId} wasn't imported. Exception: {operationException}");
                        else
                            _logger.Debug($"{partner.PartnerId} attempt '{currentAttempt}' to publish page");
                    }
                } while (currentAttempt < AttemptsToPublish && !pagePublished);

                if (pagePublished)
                {
                    var message =
                        $"Marketplace scheduler has imported/updated company: '{page.PageName}' with PageID: '{page.PageLink}' and Partner Id: '{page.Id}' \n";
                    changeStatus.Invoke(message);
                    importedPages.Enqueue(message);
                    _logger.Debug(message);
                    return createdPage;
                }
            }
            catch (ValidationException ve)
            {
                var message = $"{partner.PartnerId} wasn't imported.";

                _logger.Error($"{message} Exception: {ve}");
            }
            catch (Exception e)
            {
                var message = $"{partner.PartnerId} wasn't imported.";
                errors.Enqueue($"{message} {e.Message}");
                _logger.Error($"{message} Exception: {e}");
            }

            try
            {
                changeStatus.Invoke($"Imported '{importedCompanies.Count}' company pages. Errors: {errors.Count}");
            }
            catch (Exception e)
            {
                _logger.Information($"Scheduler job exception in the OnStatusChanged. Exception: {e}");
            }

            return null;
        }

        #endregion
    }
}