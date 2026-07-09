using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.ProductCatalog.Job
{
    /// <summary>
    /// A scheduled job that get product from API and import item to Product Page
    /// </summary>
    [ScheduledPlugIn(DisplayName = Global.ProductCatalogImportJobName,
        Description = "Imports 'Products' from Product Catalog. This schedule job imports product items.",
        SortIndex = 1, IntervalType = ScheduledIntervalType.Days, IntervalLength = 1, DefaultEnabled = true)]
    public class ProductCatalogImportJob : ScheduledJobBase
    {
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly IProductImportHelper _productImportHelper;
        private readonly IWebsiteLogger _logger;

        protected ConcurrentQueue<string> Errors { get; set; }

        protected ConcurrentQueue<string> WarningMessages { get; set; }

        protected ConcurrentQueue<string> ImportedPages { get; set; }
        protected ConcurrentQueue<string> DeletedPages { get; set; }
        protected ConcurrentBag<ProductPage> ImportedProducts { get; set; }

        private readonly StringBuilder _summaryMessage = new();
        
        private readonly IRAppService _rAppService;

        public ProductCatalogImportJob(IWebsiteLogger logger, IRAppService rAppService)
        {
            _logger = logger;
            _rAppService = rAppService;
            IsStoppable = true;

            _cancellationTokenSource = new CancellationTokenSource();
            _productImportHelper = ServiceLocator.Current.GetInstance<IProductImportHelper>();

            Errors = new ConcurrentQueue<string>();
            WarningMessages = new ConcurrentQueue<string>();
            ImportedPages = new ConcurrentQueue<string>();
            DeletedPages = new ConcurrentQueue<string>();
            ImportedProducts = new ConcurrentBag<ProductPage>();
        }

        public override string Execute()
        {
            var globalSiteSettings = SiteSettingHelpers.SettingRepository.GetGlobalSiteSettings();
            var retryMaxAttempts = globalSiteSettings.RetryPortfolioJobMaxAttempts ?? 0;
            var retryDelaySeconds = globalSiteSettings.RetryPortfolioJobDelayInSeconds ?? 1;

            // Reset rApp related tables to force a full re-import of rApp filters and values.
            if (globalSiteSettings.ForceReImportRAppProducts)
            {
                _rAppService.ResetRAppProductsImport();
            }
            
            return RunWithRetry(retryMaxAttempts, retryDelaySeconds);
        }

        private string RunWithRetry(int retryMaxAttempts, int retryDelaySeconds)
        {
            var listRun = new List<RunStatus>();
            double totalRetriesTimes = 0;
            var retryAttempts = 0;
            var attempt = 0;
            var hasRetryConfig = retryMaxAttempts > 0;
            var delaysPerAttempt = Enumerable.Range(1, retryMaxAttempts).Select(s => s * retryDelaySeconds).ToList();

            do
            {
                attempt++;
                var currentRun = new RunStatus
                {
                    RunNumber = attempt
                };
                listRun.Add(currentRun);
                try
                {
                    var messageBuilder = new StringBuilder($"Starting product catalog import execution");
                    if (hasRetryConfig)
                    {
                        if (retryAttempts > 0)
                        {
                            messageBuilder.Append($" {retryAttempts} of {retryMaxAttempts} retry attempt(s)");
                        }
                        else
                        {
                            messageBuilder.Append(
                                $" with a maximum of {retryMaxAttempts} retry attempts and a delay of ({retryDelaySeconds} * retryAttempts) seconds ({string.Join(", ", delaysPerAttempt)}) between retries.");
                        }
                    }
                    else
                    {
                        messageBuilder.Append($" without retry configuration");
                    }

                    OnStatusChanged(messageBuilder.ToString());

                    var jobMessage = ExecuteJobInternally();
                    if (_cancellationTokenSource.IsCancellationRequested)
                    {
                        currentRun.IsSuccess = false;
                        currentRun.Message = $"Job was cancelled - {jobMessage}";
                    }
                    else
                    {
                        currentRun.IsSuccess = true;
                        currentRun.Message = jobMessage;
                    }

                    break;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, $"Job run has error for {attempt} attempt(s)");
                    currentRun.Message = ex.Message;

                    if (retryAttempts == retryMaxAttempts)
                    {
                        currentRun.IsSuccess = false;
                        break;
                    }

                    retryAttempts++;
                    var nextWaitSeconds = retryDelaySeconds * retryAttempts;
                    var wait = TimeSpan.FromSeconds(nextWaitSeconds);
                    totalRetriesTimes += nextWaitSeconds;
                    var errorMessage =
                        $"Error Message: \"{ex.Message}\" - Will retry {retryAttempts} of {retryMaxAttempts} attempt(s) after {wait}.";

                    ResetJobLogState();

                    var messageInterval = TimeSpan.FromSeconds(2);
                    var remainingWait = wait;

                    while (remainingWait > TimeSpan.Zero)
                    {
                        var delay = remainingWait < messageInterval ? remainingWait : messageInterval;

                        if (_cancellationTokenSource.IsCancellationRequested)
                        {
                            break;
                        }

                        OnStatusChanged(
                            $"{errorMessage} - Waiting for next retry in {remainingWait.TotalSeconds:F0} second(s)...");

                        Thread.Sleep(delay);
                        remainingWait -= delay;
                    }

                    if (!_cancellationTokenSource.IsCancellationRequested)
                    {
                        continue;
                    }

                    currentRun.IsSuccess = false;
                    currentRun.Message = $"Job was cancelled - {ex.Message}";
                    break;
                }
            } while (retryAttempts <= retryMaxAttempts);

            var message =
                new StringBuilder(
                    "<style>.import-job-area p{margin:0px!important;}</style><ul class='import-job-area' style='list-style: disc'>");

            var jobIsSuccess = listRun.Any(s => s.IsSuccess);
            foreach (var runStatus in listRun)
            {
                var isInitialRun = runStatus.RunNumber == 1;
                var runStatusStr =
                    isInitialRun ? "on initial run" : $" after {runStatus.RunNumber - 1} retry attempt(s)";

                var runHeading = CreateHeadingMessage(runStatus.IsSuccess
                    ? $"The job run successfully {runStatusStr}"
                    : $"The job encountered an error {runStatusStr}");

                message.Append($"<li>{runHeading}");

                if (!string.IsNullOrWhiteSpace(runStatus.Message))
                {
                    message.Append($"{CreateInnerMessage($" - Message: {runStatus.Message}")}");
                }

                message.Append("</li>");
            }

            var jobIsRetry = listRun.Count > 1;
            var retryHeading = jobIsRetry
                ? jobIsSuccess
                    ? $"after {retryAttempts} of {retryMaxAttempts} retry attempt(s)"
                    : $"after reaching max retry attempt(s) ({retryAttempts} of {retryMaxAttempts})"
                : "without any retry";
            var summaryHeading =
                _cancellationTokenSource.IsCancellationRequested
                    ? CreateHeadingMessage("The job was cancelled")
                    : jobIsSuccess
                        ? $"{CreateHeadingMessage($"The job run successfully {retryHeading}")}"
                        : $"{CreateHeadingMessage($"The job run fail {retryHeading}")}";

            message.Insert(0, summaryHeading);

            message.Append("</ul>");

            if (_cancellationTokenSource.IsCancellationRequested)
            {
                return message.ToString();
            }

            if (!jobIsSuccess)
            {
                throw new Exception(message.ToString());
            }

            return message.ToString();
        }

        private string ExecuteJobInternally()
        {
            var sw = new Stopwatch();
            sw.Start();

            _productImportHelper.ImportFromProductCatalog(_cancellationTokenSource,
                OnStatusChanged, ImportedPages, Errors, WarningMessages, DeletedPages, ImportedProducts);

            sw.Stop();

            if (!_cancellationTokenSource.IsCancellationRequested)
            {
                OnStatusChanged("Import product catalog was completed.");
            }

            var resultMessage = GetJobResultMessage();
            if (Errors.Count > 0)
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
            var deletedPages = DeletedPages.Count > 0 ? string.Join(", ", DeletedPages) : "none";
            var importedPages = ImportedPages.Count > 0 ? string.Join(", ", ImportedPages) : "none";

            var commonMessage =
                $"{Environment.MachineName} - Imported pages: ({ImportedPages.Count}) - {importedPages}; \n Errors: {Errors.Count}; \n Deleted pages: ({DeletedPages.Count}) - '{deletedPages}'<br>";
            if (WarningMessages.Any())
            {
                commonMessage += $" - Warning Messages: <pre style='margin-left:20px'>- {string.Join("\n- ", WarningMessages)}</pre>";
            }

            var message = Errors.Count == 0
                ? commonMessage
                : $"{commonMessage} - Errors: <pre style='margin-left:20px'>- {string.Join("\n- ", Errors)}</pre>";


            return message;
        }

        private void ResetJobLogState()
        {
            Errors.Clear();
            WarningMessages.Clear();
            DeletedPages.Clear();
            ImportedPages.Clear();
            ImportedProducts.Clear();
        }

        private string CreateHeadingMessage(string message)
        {
            return $"<p><b>{message}</b></p>";
        }
        
        private string CreateInnerMessage(string message)
        {
            return $"<div style='margin-left:20px'>{message}</div>";
        }

        private class RunStatus
        {
            public int RunNumber { get; set; }

            public string Message { get; set; }

            public bool IsSuccess { get; set; }
        }
    }
}