using System;
using System.Threading.Tasks;
using EPiServer.Framework.Cache;
using Ericsson.Core.Models.RedisCache;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Repository;

namespace Ericsson.Infrastructure.Repository
{
    /// <summary>
    /// Default implementation for ICustomerRepository (provide access to Ebiz customer's stored information like selected market &amp; portal Id). This class also provide an in-memory caching mechanism for the customer's data.
    /// </summary>
    public class CustomerRepository: ICustomerRepository
    {
        private IRedisCacheHelpers _redisCacheHelpers;
        private IObjectInstanceCache _objectInstanceCache;
        private const string CacheKeyPrefix = "Customer_Object_Cache:{0}";

        public CustomerRepository(IRedisCacheHelpers redisCacheHelpers, IObjectInstanceCache objectInstanceCache)
        {
            _objectInstanceCache = objectInstanceCache;
            _redisCacheHelpers = redisCacheHelpers;
            _redisCacheHelpers.Subscribe(KeyChanged);
        }

        public async Task<Customer> GetCustomerInfoAsync(string loweredSignum)
        {
            var cacheKey = string.Format(CacheKeyPrefix, loweredSignum);
            if (_objectInstanceCache.Get(cacheKey) is Customer customer)
                return customer;
            
            customer = await _redisCacheHelpers.Get<Customer>(loweredSignum);
            if (customer != null)
                _objectInstanceCache.Insert(cacheKey, customer, 
                    new CacheEvictionPolicy(TimeSpan.FromHours(8), CacheTimeoutType.Absolute));

            return customer;
        }

        public async Task SetCustomerInfoAsync(string key, Customer value, TimeSpan expiry)
        {
            await _redisCacheHelpers.Set(key, value, expiry);
            var cacheKey = string.Format(CacheKeyPrefix, key);
            _objectInstanceCache.Remove(cacheKey);
        }

        public void KeyChanged(string key)
        {
            var cacheKey = string.Format(CacheKeyPrefix, key);
            if (_objectInstanceCache.Get(cacheKey) is Customer)
                _objectInstanceCache.Remove(cacheKey);
        }
    }
}
