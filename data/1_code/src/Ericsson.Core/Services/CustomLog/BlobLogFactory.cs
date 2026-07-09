using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EPiServer.Azure.Blobs.Internal;
using EPiServer.Framework.Blobs;

namespace Ericsson.Core.Services.CustomLog
{
    /// <summary>
    /// Create blog log service
    /// </summary>
    public static class BlobLogFactory
    {
        /// <summary>
        /// Create blog log service based on blob type
        /// </summary>
        /// <param name="blob">blob need to get log service</param>
        /// <returns>Corresponding blob log service</returns>
        public static IBlobLogService CreateService(Blob blob)
        {
            return blob is AzureBlob ? new AzureBlobLogService() : new FileBlobLogService();
        }
    }
}
