#nullable enable
using EPiServer.Data.Dynamic;
using EPiServer.Logging;
using EPiServer.Scheduler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EnumsNET;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.MailService;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Schedulers.Base
{
    public abstract class EricssonBaseScheduleJob : ScheduledJobBase
    {
        protected readonly CancellationTokenSource CancellationTokenSource;
        protected readonly CancellationToken CancellationToken;
        protected readonly ILogger Logger;
        protected readonly StringBuilder SummaryMessage;
        protected readonly StringBuilder Message;
        protected DateTimeOffset LastMessageTime;
        private readonly IScheduledJobRepository _scheduledJobRepository;

        protected ScheduledJob CurrentJob
        {
            get
            {
                if (_currentJob != null)
                {
                    return _currentJob;
                }

                _currentJob = _scheduledJobRepository.Get(ScheduledJobId);
                return _currentJob;
            }
        }

        private ScheduledJob? _currentJob;

        /// <summary>
        /// Interval time to show message for client
        /// </summary>
        protected virtual TimeSpan IntervalMessageTime => TimeSpan.FromSeconds(3);

        /// <summary>
        /// Job logger service, could be override, default will get default CommonLogger
        /// </summary>
        protected CommonLogger JobLogger
        {
            get { return _defaultLogger ??= ServiceLocator.Current.GetInstance<CommonLogger>(); }
            set => _defaultLogger = value;
        }

        private CommonLogger? _defaultLogger;

        protected EricssonBaseScheduleJob()
        {
            Logger = LogManager.GetLogger(typeof(EricssonBaseScheduleJob));
            SummaryMessage = new StringBuilder();
            Message = new StringBuilder();
            LastMessageTime = DateTimeOffset.UtcNow;
            CancellationTokenSource = new CancellationTokenSource();
            CancellationToken = CancellationTokenSource.Token;
            IsStoppable = true;
            _scheduledJobRepository = ServiceLocator.Current.GetInstance<IScheduledJobRepository>();
        }

        public override string Execute()
        {
            try
            {
                var result = ExecuteInternal();
                CancellationToken.ThrowIfCancellationRequested();
                return result;
            }
            catch (Exception e)
            {
                if (CancellationToken.IsCancellationRequested)
                {
                    return "Stop of job was called.";
                }

                Logger.Error("Job got exception", e);
                throw;
            }
        }

        protected abstract string ExecuteInternal();

        public override void Stop()
        {
            CancellationTokenSource.Cancel();
            base.Stop();
        }

        protected void ShowLastMessage(int sleepInSeconds = 1000)
        {
            if (Message.Length <= 0)
            {
                return;
            }

            OnMessageChanged(Message.ToString());
            Thread.Sleep(sleepInSeconds);
        }

        protected string GetSummary()
        {
            return
                $"Job execution completed. The details log can be downloaded here: {GetDownloadLink()}.";
        }

        protected string GetDownloadLink()
        {
            return
                $"<a href='{JobHelper.GetDownLoadUrl(JobLogger.LogFile, CurrentJob.Name)}' target='_blank' rel='noopener'>log file {DateTime.Now:s}.txt</a>";
        }

        protected virtual void OnMessageChanged(string statusMessage, bool isImmediately = false,
            bool shouldLog = false, bool addToSummary = false)
        {
            if (addToSummary)
            {
                SummaryMessage.AppendLine($"{statusMessage}");
            }

            if (shouldLog)
            {
                JobLogger.WriteLog(statusMessage);
            }

            Message.Append($" - {statusMessage}");

            // All message is written within IntervalMessageTime will be stored in memory, then will be flushed later
            // Time for 2 times message was showing is IntervalMessageTime - default is 30s
            if (isImmediately || ShouldShowMessage())
            {
                base.OnStatusChanged(Message.ToString());

                // remove current message
                Message.Clear();
                // store last time message has been flushed
                LastMessageTime = DateTimeOffset.UtcNow;
            }
        }

        /// <summary>
        /// if 2 written time was more than IntervalMessageTime (default is 30s), message should be showing
        /// </summary>
        /// <returns></returns>
        private bool ShouldShowMessage()
        {
            return LastMessageTime <= DateTimeOffset.UtcNow.Add(-IntervalMessageTime);
        }

        /// <summary>
        /// Get last time job run successfully
        /// </summary>
        /// <param name="createIfNotExisted">create a default value if not existed</param>
        /// <typeparam name="T"></typeparam>
        /// <returns>last time execution information</returns>
        protected BaseJobExecutionInfoStore GetLastStatus<T>(bool createIfNotExisted = true)
            where T : BaseJobExecutionInfoStore, new()
        {
            var store = typeof(T).GetOrCreateStore();
            var existingData = store.LoadAll<T>()
                .FirstOrDefault(_ => _.JobId == ScheduledJobId);
            if (existingData != null)
            {
                return existingData;
            }

            existingData = new T
            {
                JobId = ScheduledJobId,
                LastExecTime = DateTime.UtcNow.AddDays(-1),
                ErrorItems = new List<ErrorItem>()
            };
            if (createIfNotExisted)
            {
                store.Save(existingData);
            }

            return existingData;
        }

        /// <summary>
        /// save last time job run successfully 
        /// </summary>
        /// <param name="newStatus"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected BaseJobExecutionInfoStore SaveLastStatus<T>(T newStatus) where T : BaseJobExecutionInfoStore
        {
            var store = typeof(T).GetOrCreateStore();
            var existingData = store.LoadAll<T>()
                .FirstOrDefault();
            if (existingData != null)
            {
                newStatus.Id = existingData.Id;
            }

            store.Save(newStatus);

            return newStatus;
        }


        protected async Task<bool> NotifyUserMessage(string message)
        {
            try
            {
                await using var scope = ServiceLocator.Current.CreateAsyncScope();
                var configuration = scope.ServiceProvider.GetInstance<GeneralConfiguration>();

                var globalSiteSettings = scope.ServiceProvider.GetInstance<ISettingRepository>()
                    .GetSiteSettingsForSite(new ContentReference(5));

                var notifierUsersEmail = globalSiteSettings?.NotificationUsersEmail?.Split(",").Select(_ => _.Trim())
                    .Where(_ => !string.IsNullOrWhiteSpace(_)).ToList();
                if (notifierUsersEmail?.Any() != true)
                {
                    OnMessageChanged($"No user mail found in settings");
                    return true;
                }

                var jobRepo = scope.ServiceProvider.GetInstance<IScheduledJobRepository>();
                var currentJob = jobRepo.Get(ScheduledJobId);
                var mailMessage = new StringBuilder();
                mailMessage.AppendLine(
                        $"Execute job {currentJob.Name} - environment {configuration.Environment} got error")
                    .AppendLine(message);

                var mailService = scope.ServiceProvider.GetInstance<IMailService>();
                var sendMailTasks = notifierUsersEmail.Select(userMail => mailService.SendAsync(new MailRequest
                {
                    Body = mailMessage.ToString(),
                    Subject = $"Execute job {currentJob.Name} got error",
                    ToEmail = userMail,
                }));
                var sendMailResult = await Task.WhenAll(sendMailTasks);
                return sendMailResult.All(_ => _);
            }
            catch (Exception e)
            {
                Logger.Error($"notify message error", e);
                return false;
            }
        }

        protected virtual void ThrowIfCancellationRequested()
        {
            CancellationToken.ThrowIfCancellationRequested();
        }

        protected virtual async Task ThrowIfCancellationRequestedAsync(int waitMilliseconds = 0)
        {
            if (waitMilliseconds > 0)
            {
                await Task.Delay(waitMilliseconds, CancellationToken);
            }

            CancellationToken.ThrowIfCancellationRequested();
        }

        protected virtual string GetErrorHtml(List<string> errorsMessage)
        {
            const int maxErrorMessageChars = 5000;
            string? shortMessages = null;
            var messages = new StringBuilder();
            foreach (var error in errorsMessage)
            {
                messages.Append($"<pre> - {error}</pre>");
                if (shortMessages == null && messages.Length > maxErrorMessageChars)
                {
                    shortMessages = messages.ToString();
                }
            }

            var messageStr = messages.ToString();
            shortMessages ??= messageStr;
            var messageHash = messageStr.GetHashCode();

            return $"{shortMessages}<span class=\"message-distinct\" style=\"display:none\">${messageHash}</span>";
        }

        protected virtual void ThrowIfErrors(List<string> errorsMessage, string detailResults = "")
        {
            if (errorsMessage.Any())
            {
                var error = $"The job execution failed. {GetErrorHtml(errorsMessage)}";
                if (!string.IsNullOrWhiteSpace(detailResults))
                {
                    error += $" </br> {detailResults}";
                }

                throw new Exception(error);
            }
        }
    }

    public class JobMessageResultExtend : JobMessageResult
    {
        public IContent? Content { get; set; }
    }

    public class JobMessageResult
    {
        public string Key { get; set; } = null!;

        public string Message { get; set; } = null!;

        public JobResultStatus Status { get; set; }

        public override string ToString()
        {
            var message = $"Key: {Key} - status: {Status.AsString()}";
            if (!string.IsNullOrWhiteSpace(Message))
            {
                message += $" - message: {Message}";
            }

            return message;
        }
    }

    public enum JobResultStatus
    {
        None,
        Success,
        Error
    }
}