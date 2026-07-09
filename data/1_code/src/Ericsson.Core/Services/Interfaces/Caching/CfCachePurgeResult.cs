using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.Caching
{
    public class CfCachePurgeResult
    {
        public bool Success { get; set; }
        public List<CfCachePurgeError> Errors { get; set; } = new();
    }
}