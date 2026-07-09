using System;
using System.Threading.Tasks;
using Ericsson.Core.Helpers;
using StackExchange.Redis;
using Ericsson.Core.Services.Interfaces.Caching;

namespace Ericsson.Core.Services.Implementations.Caching
{
    public class RedisCacheHelpers : IRedisCacheHelpers
    {
        private IConnectionMultiplexer _connection;
        private readonly IRedisConnectionFactory _connectionFactory;

        public RedisCacheHelpers(IRedisConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private void SetupConnection()
        {
            if (_connection == null)
                _connection = _connectionFactory.GetConnection();
        }

        public async Task<T> Get<T>(string key)
        {
            SetupConnection();
            var database = _connection.GetDatabase();

            return await database.GetAsync<T>(key);
        }

        public async Task Set(string key, object value, TimeSpan expiry)
        {
            SetupConnection();
            var database = _connection.GetDatabase();
            await database.SetAsync(key, value, expiry);
        }

        public async Task Delete(string key)
        {
            SetupConnection();
            var database = _connection.GetDatabase();

            await database.DeleteAsync(key);
        }

        /// <summary>Subscribes the specified callback to Redis keyspace notification event. Whenever a key is modified (add / update / delete / expired) the callback would be called.</summary>
        /// <param name="callback">The callback.</param>
        public void Subscribe(Action<string> callback)
        {
            SetupConnection();
            var subscriber = _connection.GetSubscriber();

            // Default channel is database 0
            subscriber.Subscribe("__keyspace@0__:*", (channel, value) => callback(GetKey(channel)));
        }

        /// <summary>Gets the actual redis key being modified from the Redis notification</summary>
        /// <param name="channel">The channel.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        private static string GetKey(string channel)
        {
            // The key is separated from channel by ':' delimiter
            var index = channel.IndexOf(':');
            if (index >= 0 && index < channel.Length - 1)
                return channel.Substring(index + 1);

            // we didn't find the delimiter, so just return the whole thing
            return channel;
        }
    }
}
