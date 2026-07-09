using System;
using System.Threading.Tasks;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Logging;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace Ericsson.Core.Helpers
{
    public static class RedisCacheHelpersExtensions
    {
        private static readonly IWebsiteLogger Logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();

        public static async Task<T> GetAsync<T>(this IDatabase cache, string key)
        {
            var value = await cache.StringGetAsync(key);

            return value.IsNullOrEmpty ? default(T) : Deserialize<T>(value);
        }

        public static async Task<object> GetAsync(this IDatabase cache, string key)
        {
            var value = await cache.StringGetAsync(key);
            return value.IsNullOrEmpty ? null : Deserialize<object>(value);
        }

        public static async Task SetAsync(this IDatabase cache, string key, object value)
        {
            await cache.StringSetAsync(key, Serialize(value));
        }

        public static async Task SetAsync(this IDatabase cache, string key, object value, TimeSpan? expiry)
        {
            await cache.StringSetAsync(key, Serialize(value), expiry);
        }

        public static async Task DeleteAsync(this IDatabase cache, string key)
        {
            await cache.KeyDeleteAsync(key);
        }

        private static string Serialize(object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        private static T Deserialize<T>(string value)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(value);
            }
            catch (JsonSerializationException jsx)
            {
                Logger.Error(jsx, "Cannot deserialize JSON from Redis cache");
                return default(T);
            }
        }
    }
}
