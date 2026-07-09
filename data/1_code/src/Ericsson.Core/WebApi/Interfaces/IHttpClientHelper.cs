using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Models;
using System.IO;
using System.Threading.Tasks;

namespace Ericsson.Core.WebApi.Interfaces
{
    public interface IHttpClientHelper<TClientType> where TClientType: BaseClientType
    {
        Task<T> Get<T>(ApiConfiguration config);
        Task<T> Post<T>(ApiConfiguration config, T data);
        //Task<T> PostAsSoapXml<T>(ApiConfiguration config, object data);
        Task<string> PostAsXml<T>(ApiConfiguration config, string xmlText);
        Task<string> PostAsJson<T>(ApiConfiguration config, string jsonText);
        Task<TOutput> Post<TInput, TOutput>(ApiConfiguration config, TInput data);
        Task<T> Put<T>(ApiConfiguration config, T data);
        Task Delete(ApiConfiguration config);
        Task<FileInfo> Download(ApiConfiguration config, FileInfo fileInfo);
    }
}
