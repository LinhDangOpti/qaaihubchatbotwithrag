using System;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Framework.Blobs;

namespace Ericsson.Core.Services.CustomLog
{
    /// <summary>
    /// Blob log service
    /// </summary>
    public interface IBlobLogService
    {

        /// <summary>
        /// Write message to log file
        /// </summary>
        /// <param name="blob">blob log file</param>
        /// <param name="message">log message</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task WriteLogAsync(Blob blob, string message, CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove all expired log files of specific container blob
        /// </summary>
        /// <param name="removeBeforeTime">expired time</param>
        /// <param name="containerGuid">container log</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task RemoveLogFilesOfContainerAsync(DateTime removeBeforeTime, Guid containerGuid,
            CancellationToken cancellationToken = default);
    }
}
