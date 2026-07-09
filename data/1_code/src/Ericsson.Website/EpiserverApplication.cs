namespace Ericsson.Website
{
    public class EpiserverApplication
    {

        /// <summary>
        /// Gets the version of the Ericsson.Website assembly.
        /// </summary>
        /// <value>
        /// The version with dot separator "." removed.
        /// </value>
        public static string Version =>
            typeof(EpiserverApplication).Assembly.GetName().Version?.ToString().Replace(".", "");
    }
}
