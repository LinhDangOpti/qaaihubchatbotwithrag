using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Search;
using Ericsson.Core.Models.ViewModels.Paging;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class SearchResultsPageModel : PageViewModel<DefaultSearchPage>
    {
        public IWebsiteSearchResult SearchResult { get; set; }
        public SearchPagingModel Paging { get; set; }

        public SearchResultsPageModel(DefaultSearchPage currentPage) 
            : base(currentPage)
        {
        }
    }
}