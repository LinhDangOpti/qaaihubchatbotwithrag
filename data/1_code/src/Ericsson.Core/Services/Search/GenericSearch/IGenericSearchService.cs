using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks.GenericSearch;
using Ericsson.Core.Services.Search.GenericSearch.Models;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Search.GenericSearch
{
    /// <summary>
    /// Generic search service
    /// </summary>
    /// <typeparam name="T">Item response detail</typeparam>
    public interface IGenericSearchService<T> where T : GenericSearchItem
    {
        Task<SearchContentResponse<T>> Search(string blockId, string searchText, int pageNumber, string searchLanguage);

        Task<SearchContentResponse<T>> Search(GenericSearchBlock block, string searchText, int pageNumber, string searchLanguage);
    }
}
