using EPiServer.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace EPiServer.CdnSupport
{
    public class CacheHeaderPreProcessor : IStaticFilePreProcessor
    {
        private readonly IOptions<CdnSupportOptions> _options;

        public int Order => 1000000;

        public CacheHeaderPreProcessor(IOptions<CdnSupportOptions> options)
        {
            this._options = options;
        }

        public void PrepareResponse(StaticFileResponseContext staticFileResponseContext)
        {
            if (!staticFileResponseContext.Context.User?.Identity?.IsAuthenticated ?? false)
            {
                var headers = staticFileResponseContext.Context.Response.GetTypedHeaders();
                var cc = new Microsoft.Net.Http.Headers.CacheControlHeaderValue();
                cc.MaxAge = _options.Value.MaxAge;
                cc.Public = true;
                headers.CacheControl = cc;
                headers.Append(Constants.CdnCacheControl, $"public, max-age={_options.Value.MaxAge.Value.TotalSeconds.ToString(NumberFormatInfo.InvariantInfo)}");
            }
        }
    }
}
