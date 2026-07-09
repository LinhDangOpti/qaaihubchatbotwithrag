namespace Ericsson.Core.Schedulers.Marketplace.Models.Service
{
    public class PaginationData
    {
        public int CurrentPage { get; set; }
        public int NumberOfPages { get; set; }
        public int PageSize { get; set; }
        public int TotalNumberOfResults { get; set; }
    }
}