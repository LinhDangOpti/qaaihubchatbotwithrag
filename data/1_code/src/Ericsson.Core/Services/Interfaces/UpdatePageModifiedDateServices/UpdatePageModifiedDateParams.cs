using System;
using System.Threading;

namespace Ericsson.Core.Services.Interfaces.UpdatePageModifiedDateServices
{
    public class UpdatePageModifiedDateParams
    {
        public CancellationToken CancellationToken { get; set; }
        public Action<string> StatusUpdateCallback { get; set; }
        
        public DateTime LastReadTime { get; set; }
        
        public DateTime ReadTo { get; set; }
    }
}