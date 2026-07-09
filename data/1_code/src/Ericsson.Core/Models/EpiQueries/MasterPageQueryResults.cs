namespace Ericsson.Core.Models.EpiQueries
{
    /// <summary>
    /// Master page query result information
    /// </summary>
    public class MasterPageQueryResults
    {
        /// <summary>
        /// master page id
        /// </summary>
        public int PageId { get; set; }

        /// <summary>
        /// master language id
        /// </summary>
        public int LanguageId { get; set; }

        /// <summary>
        /// Row index of current content in list results
        /// </summary>
        public long RowNumber { get; set; }
    }
}
