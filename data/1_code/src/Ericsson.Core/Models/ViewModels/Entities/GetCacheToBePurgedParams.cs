using System;

namespace Ericsson.Core.Models.ViewModels.Entities
{
    public class GetCacheToBePurgedParams
    {
        public DateTime? CreatedFromUtc { get; set; }

        public DateTime? CreatedToUtc { get; set; }
    }
}