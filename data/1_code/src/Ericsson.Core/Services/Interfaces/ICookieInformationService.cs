using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Principal;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces
{
    public interface ICookieInformationService
    {
        Task CreateCustomStoreCookieKey(CookieSigningInContext signingInContext);
        Task InsertCache(string key, AuthenticationTicket data, bool toLocal = true, bool toRedis = true);
        Task<AuthenticationTicket> GetCache(string key, bool updateLocalFromRedisWhenMissing = true);
        Task<bool> RemoveCache(string key);
    }
}
