using System.Collections.Generic;

namespace Ericsson.Core.Business.EPiForms
{
    public class EpiFormCustomValidationResult
    {
        public bool IsValid { get; set; }
        public IDictionary<string, string> Errors { get; set; } = new Dictionary<string, string>();
    }
}