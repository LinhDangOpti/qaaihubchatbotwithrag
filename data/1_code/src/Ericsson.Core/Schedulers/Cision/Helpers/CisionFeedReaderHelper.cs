using Ericsson.Core.Schedulers.Cision.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Xml;
using System.Xml.Serialization;

namespace Ericsson.Core.Schedulers.Cision.Helpers
{
    /// <inheritdoc />
    /// <summary>
    /// The helper class implementation to provide method to read Cision XML feed and deserialize it to a strong typed model.
    /// </summary>
    /// <seealso cref="T:Ericsson.Core.Schedulers.Cision.Interfaces.ICisionFeedReaderHelper" />
    public class CisionFeedReaderHelper : ICisionFeedReaderHelper
    {
        private readonly IWebsiteLogger _logger;

        public CisionFeedReaderHelper(IWebsiteLogger logger)
        {
            _logger = logger;
        }

        /// <inheritdoc />
        /// <summary>
        /// Loads the cision content from specified url and deserialize it to a type of cision model class (T).
        /// </summary>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns></returns>
        public T LoadFeed<T>(string feedUrl) where T: class 
        {
            T result;

            try
            {
                using (var reader = new XmlTextReader(feedUrl))
                {
                    var serializer = new XmlSerializer(typeof(T));
                    result = (T)serializer.Deserialize(reader);
                }
            }
            catch (Exception e)
            {
                result = null;
                _logger.Error($"Error downloading / parsing Cision feed: '\"{feedUrl}\"'. Exception: {e}");
            }

            return result;
        }
    }
}
