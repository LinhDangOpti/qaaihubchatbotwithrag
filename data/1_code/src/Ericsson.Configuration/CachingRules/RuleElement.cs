using System;

namespace Ericsson.Configuration.CachingRules
{
    /// <inheritdoc />
    /// <summary>
    /// Caching rule element in web.config file, cachingRules section.
    /// </summary>
    public class RuleElement
    {
        public string Name
        {
            get; set;
        }

        public int TimeSpanSeconds
        {
            get; set;
        }

        public TimeSpan TimeSpan => new TimeSpan(0, 0, TimeSpanSeconds);

        public string TimeoutType
        {
            get; set;
        }
    }
}
