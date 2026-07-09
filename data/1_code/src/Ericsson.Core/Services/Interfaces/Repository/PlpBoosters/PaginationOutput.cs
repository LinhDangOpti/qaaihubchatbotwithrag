using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.Repository.PlpBoosters
{
    public class PaginationOutput<T> where T : class
    {
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public List<T> Items { get; set; } = new List<T>();
    }
}