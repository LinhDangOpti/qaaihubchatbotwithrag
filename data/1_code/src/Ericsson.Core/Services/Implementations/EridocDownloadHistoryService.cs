using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Repository;

namespace Ericsson.Core.Services.Implementations
{
    public class EridocDownloadHistoryService : IEridocDownloadHistoryService
    {
        private readonly IEridocDownloadHistoryRepository _repository;

        public EridocDownloadHistoryService(IEridocDownloadHistoryRepository repository)
        {
            _repository = repository;
        }

        public Task<EridocDownloadHistoryDataListModel> GetAsync(int pageSize, int startRec, string search)
        {
            return _repository.GetAsync(pageSize, startRec, search);
        }

        public void Add(IEnumerable<EridocDownloadHistory> data)
        {
            _repository.Add(data);
        }

        public Task<EridocDownloadHistory> GetByDocumentNumberAsync(string documentNo)
        {
            return _repository.GetByDocumentNumberAsync(documentNo);
        }

        public Task<List<EridocDownloadHistory>> GetByFileNamesAsync(List<string> fileNameList)
        {
            return _repository.GetByFileNamesAsync(fileNameList);
        }
    }
}