#nullable enable
using System.Threading.Tasks;
using Ericsson.Website.Plugins.BulkTagging.Models;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Website.Plugins.BulkTagging.Services
{
    /// <summary>
    /// Parses an uploaded Excel file and validates its rows for bulk tagging.
    /// Full implementation is covered by task #14272.
    /// </summary>
    public interface IBulkTaggingParserService
    {
        /// <summary>
        /// Parses the uploaded Excel file and validates the content.
        /// Returns an error if the file exceeds 500 rows or contains invalid data.
        /// </summary>
        Task<BulkTaggingParseResult> ProcessAsync(IFormFile file);
    }
}
