using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;

namespace Ericsson.Core.Models.ViewModels.Paging
{
    public class PagedResultModel<T> where T: PageData
    {
        public int TotalMatching { get; set; }

        public int PageSize { get; set; }

        public int PageNumber { get; set; }

        public IEnumerable<T> Items { get; set; }

        public SearchResults<ContentInLanguageReference> SearchResult { get; set; }
    }
}
