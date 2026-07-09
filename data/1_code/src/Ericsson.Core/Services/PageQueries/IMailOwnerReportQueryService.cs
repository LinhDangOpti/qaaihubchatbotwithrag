using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.EpiQueries;
using Ericsson.Core.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Services.PageQueries
{
    public interface IMailOwnerReportQueryService
    {
        /// <summary>
        /// Get all master page satisfy query
        /// </summary>
        /// <param name="query"></param>
        /// <param name="total">total item of query</param>
        /// <returns></returns>
        public ICollection<PageData> GetPages(MasterPageQuery query, out int total);
    }

    [ServiceConfiguration(typeof(IMailOwnerReportQueryService))]
    public class MailOwnerReportQueryService : IMailOwnerReportQueryService
    {
        private readonly IMasterPageQueryDb _masterPageQueryDb;
        private readonly IContentRepository _contentRepository;
        private readonly ILanguageBranchRepository _languageBranchRepository;

        public MailOwnerReportQueryService(IMasterPageQueryDb masterPageQueryDb, IContentRepository contentRepository, ILanguageBranchRepository languageBranchRepository)
        {
            _masterPageQueryDb = masterPageQueryDb;
            _contentRepository = contentRepository;
            _languageBranchRepository = languageBranchRepository;
        }

        public ICollection<PageData> GetPages(MasterPageQuery query, out int total)
        {
            // only fetching master page
            var queryResults = (_masterPageQueryDb.Get(query, out total)).ToList();
            var items = _contentRepository.GetItems(queryResults.Select(_ => new ContentReference(_.PageId)),
                        LanguageSelector.MasterLanguage()).OfType<PageData>();

            return items.ToList();
        }
    }
}
