#nullable enable
using Ericsson.Core.Models.Dds.RecentlyChangedContents;

namespace Ericsson.Core.Services.RecentlyChangedContents
{
    /// <summary>
    /// Recently changed big table data store service
    /// </summary>
    public interface IRecentlyChangedDdsService
    {
        /// <summary>
        /// Get or create if not existed data store setting
        /// </summary>
        /// <returns></returns>
        public RecentlyChangedContentsDdsSettings GetOrCreateSetting();

        /// <summary>
        /// Update Recently changed content setting
        /// </summary>
        /// <param name="updateSettings">Setting need to update</param>
        /// <returns>Updated settings</returns>
        public RecentlyChangedContentsDdsSettings? SaveSetting(RecentlyChangedContentsDdsSettings updateSettings);
    }
}
