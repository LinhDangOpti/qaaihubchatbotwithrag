#nullable enable
using EPiServer.Find.Helpers;
using EPiServer.Framework.Blobs;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.CustomLog;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.Base
{
    /// <summary>
    /// Common job logger, using blob to log information
    /// </summary>
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient)]
    public class CommonLogger
    {
        /// <summary>
        /// interval time to write log
        /// </summary>
        protected virtual TimeSpan WriteLogInterval => TimeSpan.FromSeconds(30);

        private const string DefaultContainerId = "F32B06AE-1330-457B-B2B9-D692D205589F";
        /// <summary>
        /// blob container to store log information
        /// </summary>
        private readonly Guid _blobContainerId = new(DefaultContainerId);

        private string? _specificLogFileId = null;
        private readonly IBlobFactory _blobFactory;
        private IBlobLogService _blobLogService = null!;

        private Blob _logBlob = null!;
        private bool? _isReadyForLog;

        protected TimeSpan TimeToKeepLog = TimeSpan.FromDays(1);
        private readonly StringBuilder _memoryMessage = new();
        private DateTime _lastWriteTime = DateTime.Now;
        private static object _locker = new();

        /// <summary>
        /// check if log for current job is initialized successfully or not
        /// </summary>
        protected bool IsReadyForLog
        {
            get
            {
                _isReadyForLog ??= InitializeContainer();

                return _isReadyForLog.Value;
            }
        }

        /// <summary>
        /// Log blob information
        /// </summary>
        public Blob LogFile
        {
            get
            {
                // write all content log in memory when getting log information
                WriteLastLog();
                return _logBlob;
            }
        }

        /// <summary>
        /// create logger from container and remain time
        /// </summary>
        /// <param name="logContainer">log container, default will use common log container F32B06AE-1330-457B-B2B9-D692D205589F</param>
        /// <param name="timeToKeepLog">time to keep log in blob, default is 1 day</param>
        /// <returns></returns>
        public static CommonLogger GetLogger(string? logContainer = null, TimeSpan? timeToKeepLog = default,string? specificLogFileId = null)
        {
            timeToKeepLog ??= TimeSpan.FromDays(1);
            return Guid.TryParse(logContainer, out var containerGuid)
                ? new CommonLogger(containerGuid, timeToKeepLog.Value, specificLogFileId)
                : new CommonLogger(Guid.Parse(DefaultContainerId), timeToKeepLog.Value, specificLogFileId);
        }

        #region constructor

        public CommonLogger(IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
        }

        private CommonLogger(Guid containerGuid, TimeSpan timeToKeepLog, string? specificLogFileId = null)
        {
            TimeToKeepLog = timeToKeepLog;
            _blobContainerId = containerGuid;
            _blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
            _specificLogFileId = specificLogFileId;
        }

        #endregion

        /// <summary>
        /// set specific remaining time of log in blob
        /// </summary>
        /// <param name="timeLog">time to keep log in blob</param>
        public virtual void SetLogTime(TimeSpan timeLog)
        {
            TimeToKeepLog = timeLog;
        }

        /// <summary>
        /// Write log to blob 
        /// </summary>
        /// <param name="message"></param>
        public virtual void WriteLog(string message)
        {
            var logMessage = $"{DateTime.UtcNow.ToISO8601UTCString()} : {message}";
            _memoryMessage.AppendLine(logMessage);
            // if the time between two log writes is less than the allowed time, the log will be saved in memory
            // then will be actually write to blob later, reduce connect to blob
            if (_lastWriteTime.Add(WriteLogInterval) <= DateTime.Now)
            {
                return;
            }

            // actually write log to blob
            InternalWriteLog();
        }
        
        /// <summary>
        /// Write log to blob 
        /// </summary>
        /// <param name="message"></param>
        public virtual async Task WriteLogAsync(string message)
        {
            var logMessage = $"{DateTime.UtcNow.ToISO8601UTCString()} : {message}";
            _memoryMessage.AppendLine(logMessage);
            // if the time between two log writes is less than the allowed time, the log will be saved in memory
            // then will be actually write to blob later, reduce connect to blob
            if (_lastWriteTime.Add(WriteLogInterval) <= DateTime.Now)
            {
                return;
            }

            // actually write log to blob
            await InternalWriteLogAsync();
        }

        /// <summary>
        /// initialize log container, create log file in blob
        /// </summary>
        /// <returns></returns>
        protected virtual bool InitializeContainer()
        {
            var blobContainer = Blob.GetContainerIdentifier(_blobContainerId);
            _logBlob = !string.IsNullOrWhiteSpace(_specificLogFileId)
                ? _blobFactory.GetBlob(new Uri($"{blobContainer}/{_specificLogFileId}.txt"))
                : _blobFactory.CreateBlob(blobContainer, ".txt");
            
            _blobLogService = BlobLogFactory.CreateService(_logBlob);
            // remove all out date log file of current Logger based on TimeToKeepLog
            _blobLogService.RemoveLogFilesOfContainerAsync(DateTime.UtcNow.Add(-TimeToKeepLog), _blobContainerId);
            return true;
        }

        /// <summary>
        /// actually write all content log in memory to blob
        /// </summary>
        private async Task InternalWriteLogAsync()
        {
            if (!IsReadyForLog || _memoryMessage.Length == 0)
            {
                return;
            }

            _lastWriteTime = DateTime.Now;
            await _blobLogService.WriteLogAsync(_logBlob, _memoryMessage.ToString());
            // clear memory log
            _memoryMessage.Clear();
        }
        
        /// <summary>
        /// actually write all content log in memory to blob
        /// </summary>
        private void InternalWriteLog()
        {
           InternalWriteLogAsync().Wait();
        }


        
        private void WriteLastLog()
        {
            InternalWriteLog();
        }
        
    }
}