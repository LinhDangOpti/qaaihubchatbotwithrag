using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using EPiServer.Azure.Blobs;
using EPiServer.Azure.Blobs.Internal;
using EPiServer.Framework.Blobs;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.CustomLog
{
    internal class AzureBlobLogService : IBlobLogService
    {
        private readonly ILogger _logger = LogManager.GetLogger(typeof(AzureBlobLogService));
        
        /// <summary>
        /// Max delete item parallel items send to azure
        /// </summary>
        private const int MaxItemPerDeleteRequest = 10;

        private static readonly Lazy<BlobContainerClient> BlobContainerClient = new(() =>
        {
            var options = ServiceLocator.Current.GetInstance<AzureBlobProviderOptions>();
            return new BlobContainerClient(options.ConnectionString, options.ContainerName);
        });

        public async Task WriteLogAsync(Blob blob, string message, CancellationToken cancellationToken = default)
        {
            try
            {
                if (blob is not AzureBlob azureBlob)
                {
                    return;
                }
                var logBlobName = $"{azureBlob.ID.Segments[1]}{azureBlob.ID.Segments[2]}";
                var appendBlobClient = BlobContainerClient.Value.GetAppendBlobClient(logBlobName);
                await appendBlobClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

                var maxBlockSize = appendBlobClient.AppendBlobMaxAppendBlockBytes;
                var byteWrite = Encoding.UTF8.GetBytes(message);
                var bytesLeft = byteWrite.Length;
                while (bytesLeft > 0)
                {
                    var blockSize = Math.Min(bytesLeft, maxBlockSize);
                    var bytesRead = byteWrite.Take(blockSize).ToArray();
                    await using (var memoryStream = new MemoryStream(bytesRead, 0, blockSize))
                    {
                        await appendBlobClient.AppendBlockAsync(memoryStream, cancellationToken: cancellationToken);
                    }

                    bytesLeft -= bytesRead.Length;
                }
            }
            catch (Exception e)
            {
                _logger.Error("Custom log to blob error", e);
            }
        }

        public async Task RemoveLogFilesOfContainerAsync(DateTime removeBeforeTime, Guid containerGuid, CancellationToken cancellationToken = default)
        {
            try
            {
                var blobContainer = Blob.GetContainerIdentifier(containerGuid);
                // getting all blob under blog container in Azure
                var allBlobs = await BlobContainerClient.Value.GetBlobsAsync(prefix: blobContainer.Segments[1])
                    .Where(m => !m.Deleted && m.Properties.LastModified < removeBeforeTime)
                    .ToListAsync(cancellationToken: cancellationToken);
                var start = 0;
                var totalSuccess = 0;
                while (start < allBlobs.Count)
                {
                    var deleteItems = allBlobs.Skip(start).Take(MaxItemPerDeleteRequest);
                    // delete items asynchronously , max items to delete parallel is MaxItemPerDeleteRequest
                    var deleteResults = await Task.WhenAll(deleteItems.Select(blobItem =>
                        BlobContainerClient.Value.GetBlobClient(blobItem.Name).DeleteIfExistsAsync(cancellationToken: cancellationToken)));
                    totalSuccess += deleteResults.Count(m => m);
                    start += MaxItemPerDeleteRequest;
                }

                _logger.Error($"Remove {totalSuccess}: success and {allBlobs.Count - totalSuccess}: fail ");


            }
            catch (Exception e)
            {
                _logger.Error("Custom log to blob delete out date items error", e);
            }
        }

    }
}
