using EPiServer.Core;
using System;

namespace Ericsson.Core.Models.EpiQueries
{
    public class MasterPageQuery
    {
        public PageVersionFilter PageVersionFilter { get; set; }

        /// <summary>Root content</summary>
        public ContentReference Root { get; set; }

        /// <summary>The sorting criteria</summary>
        public PageQuerySortColumn SortColumn { get; set; }

        /// <summary>The sort direction, 0 ascending, 1 descending</summary>
        public PageSortDirection SortDirection { get; set; }

        /// <summary>The page size</summary>
        public int PageSize { get; set; }

        /// <summary>The page number</summary>
        public int PageNumber { get; set; }

        /// <summary>Start date</summary>
        public DateTime? StartDate { get; set; }

        /// <summary>End date</summary>
        public DateTime? StopDate { get; set; }

        /// <summary>changed by</summary>
        public string ChangeByUserName { get; set; }

        /// <summary>published by</summary>
        public string PublishedByName { get; set; }

    }

    public enum PageQuerySortColumn
    {
        PageName,
        StartPublish,
        StopPublish,
        ChangedBy,
        Saved,
        Changed,
        ExternalURL,
        PageTypeName,
    }

    public enum PageSortDirection
    {
        Ascending,
        Descending,
    }

    /// <summary>
    /// 
    /// </summary>
    public enum PageVersionFilter
    {
        /// <summary>
        /// get all master page, no matter has version or not
        /// </summary>
        None,
        /// <summary>
        /// filter out all master page that have version page
        /// </summary>
        HasVersion,
        /// <summary>
        /// master page that has any version pages haven't been updated after master changed
        /// </summary>
        HasOutDateVersion
    }
}
