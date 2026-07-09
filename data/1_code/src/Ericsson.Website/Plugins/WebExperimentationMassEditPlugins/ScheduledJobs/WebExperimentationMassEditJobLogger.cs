#nullable enable
using EPiServer.Framework.Blobs;
using Ericsson.Core.Schedulers;
using System;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.ScheduledJobs
{
    public sealed class WebExperimentationMassEditJobLogger : JobLoggerBase
    {
        private static readonly Guid _blobContainerGuid = new("8EF9D47A-4B19-42B8-ADDB-B09A83E1889A");

        /// <inheritdoc/>
        public WebExperimentationMassEditJobLogger(IBlobFactory blobFactory) : base(_blobContainerGuid, blobFactory)
        {
        }
    }
}
