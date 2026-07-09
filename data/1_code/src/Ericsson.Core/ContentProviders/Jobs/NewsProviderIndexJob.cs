using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;

namespace Ericsson.Core.ContentProviders.Jobs
{
    [ScheduledPlugIn(DisplayName = "Content cloning - Re-index content (customized)",
        Description = "Only cloning items will be re-index, use when we want to re-index all cloning contents but don't want to run index all items in site",
        GUID = "7C58235D-124E-4750-A3AA-834FDD8B43DE", SortIndex = 100000)]
    public class NewsProviderIndexJob : ScheduledJobBase
    {
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _logger;
        private readonly IClient _client;
        private readonly StringBuilder _summary = new();

        public NewsProviderIndexJob(IContentRepository contentRepository, IWebsiteLogger logger, IClient client)
        {
            _contentRepository = contentRepository;
            _logger = logger;
            _client = client;
        }

        public override string Execute()
        {
            if (!RemoveNewsProviderIndex())
            {
                return _summary.ToString();
            }
            ReIndexProviders();
            return _summary.ToString();
        }

        /// <summary>
        /// remove all news providers from index
        /// </summary>
        /// <returns></returns>
        private bool RemoveNewsProviderIndex()
        {
            var removeIndexStart = Stopwatch.StartNew();
            try
            {
                var removeIndexIgnoreVersion = _contentRepository
                    .GetChildren<SiteSettingsPage>(ProviderConstant.GlobalStartPageReference).FirstOrDefault()?.RemoveNewsProviderIndexIgnoreVersion == true;
                var removeStatus = removeIndexIgnoreVersion ? HardRemoveIndex() : SoftRemoveIndex();
                removeIndexStart.Stop();
                CustomOnStatusChanged($"Remove index take {removeIndexStart.Elapsed}");
                return removeStatus;
            }
            catch (Exception e)
            {
                CustomOnStatusChanged("RemoveNewsProviderIndex fail", e);
                return false;
            }

        }

        /// <summary>
        /// only remove find index of news provider items
        /// </summary>
        /// <returns></returns>
        private bool SoftRemoveIndex()
        {
            OnStatusChanged("Start soft remove index");
            var removeFilter = _client.BuildFilter<PageData>()
                .And(m => m.IsContentInNewsProvider().Match(true));

            var totalItemToRemove = _client.Search<PageData>().Filter(removeFilter).Count();
            var removeStatus = true;
            if (totalItemToRemove > 0)
            {
                var deleteByQueryResult = _client.Delete<PageData>(removeFilter);
                removeStatus = deleteByQueryResult.Ok;
            }

            CustomOnStatusChanged($"NewsProvider remove non-existed index total {totalItemToRemove} with status {removeStatus}");
            return removeStatus;
        }

        /// <summary>
        /// remove all items of news provider out of database
        /// </summary>
        /// <returns></returns>
        private bool HardRemoveIndex()
        {
            var isSuccess = true;
            OnStatusChanged($"Start hard remove news provider index");
            var query = _client.Search<IContent>()
                .Filter(m => m.ContentLink.IsExternalProvider.Match(true));
            var totalItemToRemove = query.Count();
            var offset = 0;
            var chunk = 1000;
            var deleteIds = new List<int>();
            while (offset < totalItemToRemove)
            {
                var items = query.Skip(offset).Take(chunk).Select(m => m.ContentLink).GetResult()
                    .Where(m => m.IsContentInNewsProvider()).Select(m => m.ID);
                deleteIds.AddRange(items.Except(deleteIds));
                offset += chunk;
            }

            if (deleteIds.Any())
            {
                isSuccess = _client.Delete<PageData>(m =>
                    m.ContentLink.IsExternalProvider.Match(true) & m.ContentLink.ID.In(deleteIds)).Ok;
            }
            CustomOnStatusChanged($"NewsProvider remove non-existed index total {deleteIds.Count} with status {isSuccess}");
            return isSuccess;
        }

        private void ReIndexProviders()
        {
            var startIndexTime = Stopwatch.StartNew();

            // getting all content references which belong to News Provider
            var cloningContent = _contentRepository.GetDescendents(ContentReference.RootPage)
                .Where(m => m.IsContentInNewsProvider()).ToList();
            var chunk = 50;
            var offset = 0;
            while (offset < cloningContent.Count)
            {
                try
                {
                    if (IsStoppable)
                    {
                        break;
                    }
                    var indexList = cloningContent.Skip(offset).Take(chunk).ToList();
                    offset += chunk;
                    var itemsList = _contentRepository.GetItems(indexList, CultureInfo.InvariantCulture).ToList();
                    var statusMes = $"Start index {string.Join(", ", itemsList.Select(m => $"{m.ContentLink.ID}"))}";
                    CustomOnStatusChanged(statusMes);
                    var indexResults = ContentIndexer.Instance.Index(itemsList).ToList();
                    var indexMessage =
                        $"NewsProvider index total {indexResults.Count}; success {indexResults.Count(m => m.Ok)}; fail {indexResults.Count(m => m.Ok!)}";
                    Thread.Sleep(3000);
                }
                catch (Exception e)
                {
                    CustomOnStatusChanged(e.Message, e);
                }


            }
            startIndexTime.Stop();
            CustomOnStatusChanged($"NewsProvider index takes {startIndexTime.Elapsed}");
        }

        protected void CustomOnStatusChanged(string statusMessage, Exception e = null)
        {
            OnStatusChanged(statusMessage);
            if (e != null)
            {
                _logger.Error(e, statusMessage);

            }
            else
            {
                _logger.Error(statusMessage);
            }
            _summary.AppendLine(statusMessage);
        }
    }
}
