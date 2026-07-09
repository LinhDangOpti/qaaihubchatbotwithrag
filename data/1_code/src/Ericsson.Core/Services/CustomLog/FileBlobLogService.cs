using EPiServer.Framework.Blobs;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Exception = System.Exception;

namespace Ericsson.Core.Services.CustomLog
{
    /// <summary>
    /// File blob service, usually use for development environment
    /// </summary>
    internal class FileBlobLogService : IBlobLogService
    {
        private readonly ILogger _logger = LogManager.GetLogger(typeof(FileBlobLogService));
        public async Task WriteLogAsync(Blob blob, string message, CancellationToken cancellationToken = default)
        {
            try
            {
                if (blob is not FileBlob fileBlob)
                {
                    return;
                }

                // append all content to physical file
                await File.AppendAllLinesAsync(fileBlob.FilePath, new List<string>() { message }, cancellationToken);
            }
            catch (Exception e)
            {
                _logger.Error("Custom log to blob error", e);
            }
        }

        public Task RemoveLogFilesOfContainerAsync(DateTime removeBeforeTime, Guid containerGuid,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var fileBlobProviderOptions = ServiceLocator.Current.GetInstance<FileBlobProviderOptions>();
                var containerPath = Path.Combine(fileBlobProviderOptions.Path, containerGuid.ToString("N"));
                if (!Directory.Exists(containerPath))
                {
                    Directory.CreateDirectory(containerPath);
                    return Task.CompletedTask;
                }

                var filesInContainer = Directory.GetFiles(containerPath);

                foreach (var path in filesInContainer)
                {
                    try
                    {
                        // delete all log file that has last modified date's less than expired date 
                        if (File.GetLastWriteTimeUtc(path) < removeBeforeTime)
                        {
                            File.Delete(path);
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
            }
            catch (Exception e)
            {
                _logger.Error($"remove log files of {containerGuid} got error", e);
            }

            return Task.CompletedTask;
        }
    }
}
