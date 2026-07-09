using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using Ericsson.Core.ContentProviders.Helper;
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
    [ScheduledPlugIn(DisplayName = "Content cloning - Remove all deprecated index of content (customized)",
        Description = "This job will delete all Find index of cloning unstructured content which has been not mapped but somehow index still not be removed",
        GUID = "0FBB6DF6-2269-4D63-8B27-B957F21821CE", SortIndex = 100001)]
    public class NewsProviderClearDeprecatedIndexJob : ScheduledJobBase
    {
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _logger;
        private readonly IClient _client;
        private readonly StringBuilder _summary = new();

        public NewsProviderClearDeprecatedIndexJob(IContentRepository contentRepository, IWebsiteLogger logger,
            IClient client)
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

            return _summary.ToString();
        }

        private bool RemoveNewsProviderIndex()
        {
            var removeIndexStart = Stopwatch.StartNew();
            try
            {
                // getting all news provider items
                var allCloningItemIds = GetAllMappedDataIds();
                
                // getting all index item which has been delete from existed news provider (only delete index data)
                var notExistedFilter = _client.BuildFilter<PageData>()
                    .And(m => m.IsContentInNewsProvider().Match(true))
                    .And(m => !m.ContentLink.ID.In(allCloningItemIds));

                // delete all index item which has been delete from existed news provider (only delete index data)
                var deleteItemIds = _client.Search<PageData>().Filter(notExistedFilter)
                    .Select(m => m.ContentLink.ID).GetResult().ToList();
                if (deleteItemIds.Any())
                {
                    var message =
                        $"start delete {deleteItemIds.Count} not existed items, ${string.Join(", ", deleteItemIds)}";

                    CustomOnStatusChanged(message);
                    CustomOnStatusChanged("deleting....");

                    var deletedResult = _client.Delete<PageData>(notExistedFilter);
                    return deletedResult.Ok;
                }
                return false;
            }
            catch (Exception e)
            {
                CustomOnStatusChanged("RemoveNewsProviderIndex fail", e);
                return false;
            }

        }

        private List<int> GetAllMappedDataIds()
        {
            var results = new List<int>();
            // getting all content references which belong to news provider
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
                    var itemsList = _contentRepository.GetItems(indexList, CultureInfo.InvariantCulture)
                        .OfType<PageData>().ToList();
                    var statusMes = $"Start index {string.Join(", ", itemsList.Select(m => $"{m.ContentLink.ID}"))}";
                    results.AddRange(itemsList.Select(m => m.ContentLink.ID));
                    Thread.Sleep(3000);
                }
                catch (Exception e)
                {
                    CustomOnStatusChanged(e.Message, e);
                }

            }

            return results.Distinct().ToList();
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
