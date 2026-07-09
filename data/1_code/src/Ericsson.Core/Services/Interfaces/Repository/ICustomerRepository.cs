using System;
using System.Threading.Tasks;
using Ericsson.Core.Models.RedisCache;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    /// <summary>
    /// Public interface for customer repository. Customer repository implementation should provide access to Ebiz customer's information like selected market and selected portal Id. Access key should be lowered signum.
    /// </summary>
    public interface ICustomerRepository 
    {
        Task<Customer> GetCustomerInfoAsync(string loweredSignum);

        Task SetCustomerInfoAsync(string key, Customer value, TimeSpan expiry);
    }
}
