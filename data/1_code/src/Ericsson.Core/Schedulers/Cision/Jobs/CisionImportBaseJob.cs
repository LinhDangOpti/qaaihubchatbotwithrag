using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using EPiServer.Scheduler;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Cision.Interfaces;

namespace Ericsson.Core.Schedulers.Cision.Jobs
{
    /// <summary>
    /// Base class for all Cision import schedule jobs.
    /// </summary>
    /// <seealso cref="EPiServer.Scheduler.ScheduledJobBase" />
    public abstract class CisionImportBaseJob : ScheduledJobBase
    {
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly ICisionImportHelper _cisionImportHelper;

        protected CisionImportBaseJob()
        {
            IsStoppable = true;

            _cancellationTokenSource = new CancellationTokenSource();
            _cisionImportHelper = ServiceLocator.Current.GetInstance<ICisionImportHelper>();

            Errors = new ConcurrentQueue<string>();
            ImportedPages = new ConcurrentQueue<string>();
            DeletedPages = new ConcurrentQueue<string>();
            ImportedPRs = new ConcurrentBag<PressReleasePage>();
        }

        protected DateTime ImportStartDate { get; set; }

        protected ConcurrentQueue<string> Errors { get; set; }

        protected ConcurrentQueue<string> ImportedPages { get; set; }

        protected ConcurrentQueue<string> DeletedPages { get; set; }

        protected ConcurrentBag<PressReleasePage> ImportedPRs { get; set; }

        public override string Execute()
        {
            OnStatusChanged(ImportStartDate != DateTime.MinValue
                ? $"Starting press releases import execution after '{ImportStartDate}'"
                : "Starting press releases import execution");

            var sw = new Stopwatch();
            sw.Start();

            _cisionImportHelper.ImportFromCision(ImportStartDate, _cancellationTokenSource, OnStatusChanged,
                ImportedPages, Errors, DeletedPages, ImportedPRs);

            sw.Stop();

            if (!_cancellationTokenSource.IsCancellationRequested)
            {
                OnStatusChanged(ImportStartDate != DateTime.MinValue
                    ? $"Import press releases after '{ImportStartDate}' was completed"
                    : "Import press releases was completed");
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
            OnStatusChanged("Press releases import execution was canceled");
            _cancellationTokenSource.Cancel();
            base.Stop();
        }

        protected string GetJobResultMessage()
        {
            var deletedPages = DeletedPages.Count > 0 ? string.Join(", ", DeletedPages) : "none";
            var commonMessage =
                $"{Environment.MachineName} - Imported pages: {ImportedPages.Count}; Errors: {Errors.Count}; Deleted pages: '{deletedPages}'";
            return Errors.Count == 0
                ? commonMessage
                : $"{commonMessage} \nErrors: <pre>- {string.Join("\n- ", Errors)}</pre>";
        }
    }
}