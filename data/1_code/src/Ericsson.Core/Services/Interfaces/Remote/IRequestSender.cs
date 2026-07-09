using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Remote
{
    public interface IRequestSender
    {
        Task<string> SendRequest(Uri requestUri);

        Task<string> SendRequest(HttpRequestMessage request);

        Task<string> SendRequest(string requestUrl);
    }
}
