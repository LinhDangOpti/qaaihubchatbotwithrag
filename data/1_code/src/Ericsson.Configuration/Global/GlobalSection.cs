using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Configuration.Global
{
    /// <inheritdoc />
    /// <summary>
    /// Contain global settings used on all sites in the installation, not settings that are website specific.
    /// </summary>
    public class GlobalSection
    {
        private const string _sectionName = "Global";

        public GlobalSection(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public string DontShowInFeedsCategory { get; set; }

        /// <summary>
        /// Gets the allowed web API hosts.
        /// </summary>
        /// <value>
        /// The allowed web API hosts.
        /// </value>
        public string AllowedWebApiHosts { get; set; }

        /// <summary>
        /// Split and list all allowed hosts for the web api. Is used by the BaseApiController to check if the requested host is valid to request from the site.
        /// </summary>
        public List<string> ListAllowedWebApiHosts
        {
            get
            {
                if (string.IsNullOrEmpty(AllowedWebApiHosts))
                {
                    return new List<string>();
                }

                var hosts = AllowedWebApiHosts.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                return hosts.ToList();
            }
        }
    }
}