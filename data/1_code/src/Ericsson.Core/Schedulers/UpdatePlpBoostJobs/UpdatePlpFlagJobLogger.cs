#nullable enable
using EPiServer.Framework.Blobs;
using System;

namespace Ericsson.Core.Schedulers.UpdatePlpFlagJobs
{
    public sealed class UpdatePlpFlagJobLogger : JobLoggerBase
    {
        private static readonly Guid _blobContainerGuid = new("F32B06AE-1330-457B-B2B9-D692D204463F");

        /// <inheritdoc/>
        public UpdatePlpFlagJobLogger(IBlobFactory blobFactory) : base(_blobContainerGuid, blobFactory)
        {
        }
    }
}
