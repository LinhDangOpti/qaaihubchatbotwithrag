namespace Ericsson.Core.Services.Search.GenericSearch.Models
{
    public abstract class BaseSearchDetailItem
    {
        /// <summary>
        /// Boost score of find - based on filter criteria
        /// </summary>
        public virtual double? Score { get; set; }
    }
}
