using EPiServer;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Configuration;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.SiteMap.Helpers;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.SiteMap
{
    /// <summary>
    /// Job creating sitemap.xml file for Ericsson site
    /// </summary>
    [ScheduledPlugIn(DisplayName = "Generate search engine sitemap - customized", Description =
        "Generate search engine sitemap for all sites.")]
    public class SitemapCreateJob : ScheduledJobBase
    {
        private const string StopJobMessage = "Stop of job was called.";

        private const string SettingsIncorrect =
            "Sitemap folder has not been setup in Site Settings page for the site {0}.";

        private readonly ISitemapXmlGenerator _sitemapXmlGenerator;
        private bool _stopSignaled;
        private readonly IWebsiteLogger _logger;
        private readonly ISiteDefinitionRepository _siteDefinitionRepository;
        private readonly IContentRepository _contentRepository;
        private readonly ICfCacheService _cfCacheService;
        private readonly GeneralConfiguration _generalConfiguration;

        public SitemapCreateJob()
        {
            IsStoppable = true;
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _sitemapXmlGenerator = ServiceLocator.Current.GetInstance<ISitemapXmlGenerator>();
            _siteDefinitionRepository = ServiceLocator.Current.GetInstance<ISiteDefinitionRepository>();
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _cfCacheService = ServiceLocator.Current.GetInstance<ICfCacheService>();
            _generalConfiguration = ServiceLocator.Current.GetInstance<GeneralConfiguration>();
        }

        /// <inheritdoc />
        public override string Execute()
        {
            using var scope = new JobMessageScope(OnStatusChanged, "Sitemap job prefix");
            _logger.Information("Generate search engine sitemap started..");
            string message;
            var errorMessages = new List<string>();
            JobMessageScope.OnStatusChanged("Starting generation of sitemaps");
            try
            {
                // Periodically check for stop signal
                if (_stopSignaled)
                {
                    return StopJobMessage;
                }

                // Retrieve all sites configured for the instance
                var availableSites = _siteDefinitionRepository.List();
                foreach (var siteDefinition in availableSites)
                {
                    JobMessageScope.OnStatusChanged($"Generating sitemap for site {siteDefinition.Name}");

                    // Periodically check for stop signal
                    if (_stopSignaled)
                    {
                        return StopJobMessage;
                    }

                    // Verify site definition, start page & site settings page.
                    if (_contentRepository.TryGet(siteDefinition.StartPage, out StartPage startPage))
                    {
                        if (startPage != null)
                        {
                            var siteSettingsPage = _contentRepository
                                .GetChildren<SiteSettingsPage>(startPage.ContentLink).FirstOrDefault();
                            if (siteSettingsPage != null)
                            {
                                var settingsAvailable = _sitemapXmlGenerator.VerifySettings(siteSettingsPage);
                                if (!settingsAvailable)
                                {
                                    JobMessageScope.OnStatusChanged(string.Format(SettingsIncorrect, siteDefinition.Name));
                                    continue;
                                }

                                JobMessageScope.OnStatusChanged($"Getting site data to create sitemaps for site {siteDefinition.Name}");
                                var errors = _sitemapXmlGenerator
                                    .GenerateSitemapForSingleSite(siteDefinition, siteSettingsPage).Result;
                                errorMessages.AddRange(errors);
                            }
                        }
                    }
                }

                if (_stopSignaled)
                {
                    return StopJobMessage;
                }

                // need to purge sitemap.xml, news-sitemap.xml cache after generate sitemap
                var env = _generalConfiguration.Environment;

                var hashSetUri = new HashSet<CfUri>();

                if (string.Equals(env, "Production", StringComparison.OrdinalIgnoreCase))
                {
                    hashSetUri.Add(new CfUri(Global.ProdSitemapLink));
                    hashSetUri.Add(new CfUri(Global.ProdNewsSitemapLink));
                }
                else if (string.Equals(env, "Preproduction", StringComparison.OrdinalIgnoreCase))
                {
                    hashSetUri.Add(new CfUri(Global.EwstestSitemapLink));
                    hashSetUri.Add(new CfUri(Global.EwstestNewsSitemapLink));
                }

                if (hashSetUri.Any())
                {
                    var result = _cfCacheService.PurgeUrlsAsync(hashSetUri).GetAwaiter().GetResult();
                }

                if (errorMessages.Any())
                {
                    throw new Exception($"\n {string.Join("", errorMessages.Select(_ => $"<pre>{_}</pre>"))}");
                }

                message =
                    "sitemap.xml, internal-sitemap.xml, marketplace-sitemap.xml, news-sitemap.xml are generated successfully";
            }
            catch (Exception ex)
            {
                if (_stopSignaled)
                {
                    return "Stop of job was called.";
                }

                _logger.Error(ex);

                // Throw exception to be logged in job's history
                throw;
            }

            return message;
        }

        /// <inheritdoc />
        public override void Stop()
        {
            _stopSignaled = true;
            _sitemapXmlGenerator?.Stop();

            base.Stop();
        }
    }
}