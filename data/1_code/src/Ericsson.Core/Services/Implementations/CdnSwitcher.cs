using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Services.Implementations
{
    public sealed class CdnSwitcher : ICdnSwitcher
    {
        private readonly HttpContext _httpContext;
        public const string IS_COMING_FROM_CF = "IS_COMING_FROM_CF";

        public CdnSwitcher(IHttpContextAccessor httpContextAccessor)
        {
            this._httpContext = httpContextAccessor.HttpContext;
        }

        public bool IsRequestComingFromCf()
        {
            return _httpContext != null && _httpContext.Items.TryGetValue(IS_COMING_FROM_CF, out object isComingFromCf) && (bool?)isComingFromCf == true;
        }

        public string BuildCacheKey(string originalCacheKey)
        {
            return !IsRequestComingFromCf() ? originalCacheKey : "CF_" + originalCacheKey;
        }
    }
}
