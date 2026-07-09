namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    public interface ICdnSwitcher
    {
        bool IsRequestComingFromCf();

        /// <summary>
        /// Build unique cache key for each cdn from a generic cache key.
        /// </summary>
        /// <param name="originalCacheKey"></param>
        /// <returns></returns>
        string BuildCacheKey(string originalCacheKey);
    }
}