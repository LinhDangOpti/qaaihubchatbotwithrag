using System.Collections.Generic;

namespace Ericsson.Core.Models;

/// <summary>
/// Represents a paginated result set with items, page information,
/// total record count, and query metadata.
/// </summary>
/// <typeparam name="T">The type of items included in the paginated result.</typeparam>
public class PagingModel<T>
{
    /// <summary>
    /// The collection of items returned for the current page.
    /// </summary>
    public IEnumerable<T> Items { get; set; }

    /// <summary>
    /// The number of items included per page.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// The current page number (1-based).
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// The total number of records available across all pages.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Indicates the source from which the data was queried
    /// (e.g., database, cache, search index).
    /// </summary>
    public QuerySourceType QuerySourceType { get; set; }

    /// <summary>
    /// The time taken to execute the query, in milliseconds.
    /// </summary>
    public long QueryTime { get; set; }
}