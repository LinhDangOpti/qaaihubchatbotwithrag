using StackExchange.Redis;

namespace Ericsson.Core.Services.Interfaces.Caching
{
    public interface IRedisConnectionFactory
    {
        IConnectionMultiplexer GetConnection();
    }
}