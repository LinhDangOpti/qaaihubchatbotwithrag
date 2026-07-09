using Ericsson.Core.WebApi.Models.Kaltura;
using System.Threading.Tasks;

namespace Ericsson.Core.WebApi.Interfaces
{
    public interface IKalturaClient
    {
        /// <summary>
        /// Get media information from Kaltura API
        /// </summary>
        /// <param name="entryId">Kaltura file id that stored in database</param>
        /// <param name="version">Version of file that want to get</param>
        /// <param name="useCache">If true, retrieves media from cache if available. If false, forces a direct API call bypassing the cache</param>
        /// <returns></returns>
        Task<KalturaMediaEntry> GetMediaAsync(string entryId, int version = -1, bool useCache = false);
    }
}
