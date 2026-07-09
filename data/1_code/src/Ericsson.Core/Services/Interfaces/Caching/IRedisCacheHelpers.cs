using System;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Caching
{
    public interface IRedisCacheHelpers
    {
        Task<T> Get<T>(string key);
        Task Set(string key, object value, TimeSpan expiry);
        Task Delete(string key);
        void Subscribe(Action<string> callback);
    }
}
