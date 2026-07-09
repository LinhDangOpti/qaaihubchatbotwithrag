using Ericsson.Core.Services.Interfaces.Caching;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Services.Implementations.Caching
{
    public class CfCachePurgeApiResult
    {
        public bool Success { get; set; }
        public IEnumerable<CfCachePurgeError> Errors { get; set; } = Enumerable.Empty<CfCachePurgeError>();
    }
}