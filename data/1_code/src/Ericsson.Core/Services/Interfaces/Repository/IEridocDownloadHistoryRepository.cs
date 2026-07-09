using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    public interface IEridocDownloadHistoryRepository
    {
        Task<EridocDownloadHistoryDataListModel> GetAsync(int pageSize, int startRec, string search);

        void Add(IEnumerable<EridocDownloadHistory> data);

        Task<EridocDownloadHistory> GetByDocumentNumberAsync(string documentNo);

        Task<List<EridocDownloadHistory>> GetByFileNamesAsync(List<string> fileNameList);
    }
}