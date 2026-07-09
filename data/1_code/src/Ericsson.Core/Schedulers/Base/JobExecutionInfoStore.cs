using EPiServer.Core;
using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Schedulers.Base
{
    [EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
    public class ContentAnalysisJobExecutionInfoStore : BaseJobExecutionInfoStore
    {
    }

    [EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
    public class ModifiedDateJobExecutionInfoStore : BaseJobExecutionInfoStore
    {
    }

    public class ErrorItem
    {
        public long RecentlyChangeId { get; set; }
        
        public ContentReference ContentId { get; set; }

        public int RetriesCount { get; set; }
        
    }
}