using Ericsson.Core.ContentProviders.Models.Enum;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Models
{
    /// <summary>
    /// News Provider update information 
    /// </summary>
    public class CreatedContentResult
    {
        public CreatedContentResult(UpdateContentStatus contentStatus, Result indexResult)
        {
            ContentStatus = contentStatus;
            IndexResult = indexResult;
        }

        public CreatedContentResult()
        {

        }
        
        /// <summary>
        /// Update provider status
        /// </summary>
        public UpdateContentStatus ContentStatus { get; set; }
        
        /// <summary>
        /// Update index of provider status
        /// </summary>
        public IndexStatus IndexStatus => IndexResult?.Status ?? IndexStatus.None;
        
        /// <summary>
        /// Index provider result
        /// </summary>
        public Result IndexResult { get; set; }

        public static CreatedContentResult Empty => new()
        {
            ContentStatus = UpdateContentStatus.None,
            IndexResult = Result.Empty
        };

        public static CreatedContentResult Updated(Result indexResult = null) => new()
        {
            ContentStatus = UpdateContentStatus.Updated,
            IndexResult = indexResult
        };

        public static Task<CreatedContentResult> FromEmpty => Task.FromResult(Empty);
    }
}