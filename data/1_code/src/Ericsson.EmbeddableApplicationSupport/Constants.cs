using System.Collections.Generic;

namespace Ericsson.EmbeddableApplicationSupport
{
    public class Constants
    {
        /// <summary>
        /// The embedded resource segment in the wrapper url.
        /// </summary>
        public const string EmbeddedResource = "EmbeddedResource";

        /// <summary>
        /// Gets the allowed extension for the transformation, default to js & css only. Images and other file types will not be transformed.
        /// </summary>
        /// <value>
        /// The allowed extension.
        /// </value>
        public static Dictionary<string, string> AllowedExtension =>
            new()
            {
                { ".js", "text/javascript" },
                { ".css", "text/css" },
            };

        /// <summary>
        /// The delimiter used to denote variable in resource files.
        /// </summary>
        public const string Delimiter = "$";

        /// <summary>
        /// The default parameter name for Asset Location.
        /// </summary>
        public const string AssetLocation = "AssetLocation";
    }
}
