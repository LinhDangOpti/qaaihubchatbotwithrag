using System;

namespace Ericsson.Core.Models.ViewModels.Paging
{
    public class PagingModel
    {
        protected PagingModel() { }

        public virtual int CurrentPage { get; set; }
        public virtual int TotalCount { get; set; }
        public virtual int PageSize { get; set; }
        public virtual int PageCount => (PageSize > 0 && TotalCount > 0) ? (int)Math.Ceiling((double)TotalCount/PageSize) : 0;
	}
}