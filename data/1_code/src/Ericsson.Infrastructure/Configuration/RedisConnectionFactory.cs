using Ericsson.Core.Services.Interfaces.Caching;
using StackExchange.Redis;
using System;

namespace Ericsson.Infrastructure.Configuration
{
    public class RedisConnectionFactory : IRedisConnectionFactory
    {
        private readonly Lazy<ConnectionMultiplexer> _lazyConnection;
            
        public RedisConnectionFactory(string redisConnectionString)
        {
            _lazyConnection = new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(redisConnectionString));
        }

        public IConnectionMultiplexer GetConnection()
        {
            return _lazyConnection.Value;
        }
    }
}
