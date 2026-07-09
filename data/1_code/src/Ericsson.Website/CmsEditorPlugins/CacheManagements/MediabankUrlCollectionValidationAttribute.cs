using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Ericsson.Website.CmsEditorPlugins.CacheManagements
{
    /// <summary>
    /// Validate qbank url from given list
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class MediabankUrlCollectionValidationAttribute : ValidationAttribute
    {
        private const int MaxUrlCount = 100;

        public override bool IsValid(object value)
        {
            if (value == null || value is not IEnumerable<Uri> urls)
            {
                ErrorMessage = "This attribute should never be null and should be a valid array of absolute uris.";
                return false;
            }

            if (urls.Count() > MaxUrlCount)
            {
                ErrorMessage = $"Please try purging {MaxUrlCount} urls at a time.";
                return false;
            }

            if (!urls.All(x =>
                   x.PathAndQuery.IndexOf('*') < 0
                && x.Host.Equals("mediabank.ericsson.net", StringComparison.OrdinalIgnoreCase)
                || x.Host.Equals("mediabank-acc.ericsson.net", StringComparison.OrdinalIgnoreCase)
                || x.Host.Equals("origin-mediabank.ericsson.net", StringComparison.OrdinalIgnoreCase)
                || x.Host.Equals("origin-mediabank-acc.ericsson.net", StringComparison.OrdinalIgnoreCase)
                || x.Host.Equals("ewstest.ericsson.com", StringComparison.OrdinalIgnoreCase)
                || x.Host.Equals("www.ericsson.com", StringComparison.OrdinalIgnoreCase)))
            {
                ErrorMessage = "All urls must start with one of these values: 'https://mediabank.ericsson.net/', 'https://mediabank-acc.ericsson.net/', 'https://origin-mediabank.ericsson.net/', 'https://origin-mediabank-acc.ericsson.net/', 'https://ewstest.ericsson.com/', 'https://www.ericsson.com/' AND must not contains wildcard (*) character.";
                return false;
            }

            return true;
        }
    }
}