using System.Net;
using System.Text;

namespace Ericsson.Core.Models.ViewModels.Paging
{
    public class SearchPagingModel : PagingModel
    {
        public virtual string Keyword { get; set; }
        public virtual string PageUrl { get; set; }
        public virtual string SortOrder { get; set; }
        //public string Tags { get; set; }
        //public int Category { get; set; }

        /// <summary>
        /// build search URL from Keyword, SortOrder, ... for each page index
        /// </summary>
        public virtual string BuildPagingUrl(int pageIndex = 1)
        {
            if (string.IsNullOrEmpty(PageUrl))
                return string.Empty;

            if (string.IsNullOrEmpty(Keyword))
                return PageUrl;
        
            var pagingUrl = new StringBuilder(PageUrl);
            pagingUrl.Append($"?q={Keyword}");

            if (pageIndex > 1)
                pagingUrl.Append($"&p={pageIndex}");

            if (!string.IsNullOrWhiteSpace(SortOrder))
                pagingUrl.Append($"&sort={WebUtility.UrlEncode(SortOrder)}");

            return pagingUrl.ToString();
        }
    }
}