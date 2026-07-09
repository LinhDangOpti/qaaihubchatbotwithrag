using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace Ericsson.Core.Helpers
{
    public static class HttpContentExtensions
    {
        public static async Task<T> ReadAsync<T>(this HttpContent httpContent)
        {
            return JsonConvert.DeserializeObject<T>(await httpContent.ReadAsStringAsync());
        }
    }
}
