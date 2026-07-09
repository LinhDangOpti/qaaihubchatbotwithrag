using System;
using System.IO;
using System.Runtime.CompilerServices;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Services.Implementations.Logging
{
    /// <summary>
    /// Custom logging implementation of the site.
    /// </summary>
    /// <seealso cref="T:Ericsson.Infrastructure.Logging.IWebsiteLogger" />
    [ServiceConfiguration(typeof(IWebsiteLogger), Lifecycle = ServiceInstanceScope.Singleton)]
    public class WebsiteLogger : IWebsiteLogger
    {
        private readonly ILogger _logger = LogManager.Instance.GetLogger("Ericsson.WebsiteLogger");

        #region Public methods

        /// <inheritdoc />
        public void Information(string message,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string sourceFilePath = "",
            [CallerLineNumber] int sourceLineNumber = 0)
        {
            _logger.Information(AddCallerInfoToMessage(message, memberName, sourceFilePath, sourceLineNumber));
        }

        /// <inheritdoc />
        public void Debug(string message,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string sourceFilePath = "",
            [CallerLineNumber] int sourceLineNumber = 0)
        {
            _logger.Debug(AddCallerInfoToMessage(message, memberName, sourceFilePath, sourceLineNumber));
        }

        /// <inheritdoc />
        public void Error(Exception ex)
        {
            _logger.Error(ex.Message, ex);
        }

        /// <inheritdoc />
        public void Error(Exception ex,
            string message,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string sourceFilePath = "",
            [CallerLineNumber] int sourceLineNumber = 0)
        {
            _logger.Error(AddCallerInfoToMessage(message, memberName, sourceFilePath, sourceLineNumber), ex);
        }

        /// <inheritdoc />
        public void Error(string message,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string sourceFilePath = "",
            [CallerLineNumber] int sourceLineNumber = 0)
        {
            _logger.Error(AddCallerInfoToMessage(message, memberName, sourceFilePath, sourceLineNumber));
        }

        /// <inheritdoc />
        public void Critical(string message,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string sourceFilePath = "",
            [CallerLineNumber] int sourceLineNumber = 0)
        {
            _logger.Critical(AddCallerInfoToMessage(message, memberName, sourceFilePath, sourceLineNumber));
        }

        /// <inheritdoc />
        public void Warning(string message,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string sourceFilePath = "",
            [CallerLineNumber] int sourceLineNumber = 0)
        {
            _logger.Warning(AddCallerInfoToMessage(message, memberName, sourceFilePath, sourceLineNumber));
        }

        private string AddCallerInfoToMessage(
            string message,
            string memberName = "",
            string sourceFilePath = "",
            int sourceLineNumber = 0)
        {
            string callerInfo = $"Source file: '{Path.GetFileName(sourceFilePath)}'. Line number: {sourceLineNumber}. Method name: '{memberName}'.";
            return message + " | " + callerInfo;
        }
        #endregion
    }
}
