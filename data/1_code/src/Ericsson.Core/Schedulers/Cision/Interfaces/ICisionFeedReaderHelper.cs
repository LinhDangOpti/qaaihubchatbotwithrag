namespace Ericsson.Core.Schedulers.Cision.Interfaces
{
    /// <summary>
    /// The interface for helper class which provides method to read Cision XML Feed and deserialize it to a strong typed model.
    /// </summary>
    public interface ICisionFeedReaderHelper
    {
        /// <summary>
        /// Loads the cision feed from specified url and deserialize it to type of CisionFeed.
        /// </summary>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns></returns>
        T LoadFeed<T>(string feedUrl) where T : class;
    }
}
