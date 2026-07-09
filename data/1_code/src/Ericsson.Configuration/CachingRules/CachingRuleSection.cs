using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace Ericsson.Configuration.CachingRules
{
    /// <inheritdoc />
    /// <summary>
    /// This class represent the cachingRules section in web.config file.
    /// </summary>
    public class CachingRuleSection
    {
        private const string _sectionName = "cachingRules";

        public CachingRuleSection(IConfiguration configuration)
        {
            Rules = new HashSet<RuleElement>();
            configuration.GetSection(_sectionName).Bind(this);
        }

        public int DefaultTimeSpanSeconds
        {
            get; set;
        }

        public ICollection<RuleElement> Rules
        {
            get; set;
        }
    }
}
