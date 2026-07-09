namespace Ericsson.Core.Models.Dds.SocialMedia
{
    /// <inheritdoc />
    /// <summary>
    /// Base class for all dynamic data store models of Social Media Config (Facebook, Linkedin, Twitter, Youtube)
    /// </summary>
    /// <seealso cref="T:Ericsson.Core.Models.Dds.BaseDynamicDataModel" />
    public abstract class BaseSocialMediaConfig : BaseDynamicDataModel
    {
        private int _cacheTimeoutInSec;

        /// <summary>
        /// Gets or sets the cache time out in seconds (default to 600 seconds).
        /// </summary>
        /// <value>
        /// The cache time out in seconds.
        /// </value>
        public int CacheTimeOutInSec
        {
            get => _cacheTimeoutInSec == 0 ? 600 : _cacheTimeoutInSec;
            set => _cacheTimeoutInSec = value;
        }
    }
}
