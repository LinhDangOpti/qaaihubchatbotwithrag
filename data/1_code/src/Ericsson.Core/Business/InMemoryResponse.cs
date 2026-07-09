using EPiServer.ServiceLocation;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// Return 401 static file when user is authorized but has no ebiz access
    /// </summary>
    [ServiceConfiguration(ServiceType = typeof(InMemoryResponse), Lifecycle = ServiceInstanceScope.Singleton)]
    public class InMemoryResponse
    {
        private readonly byte[] _unauthorizedPageContent;

        public InMemoryResponse(IWebHostEnvironment webHostEnvironment)
        {
            _unauthorizedPageContent = File.ReadAllBytes(Path.Combine(webHostEnvironment.WebRootPath, "Static/html/401.html"));
        }

        public byte[] UnauthorizedPageContent
        {
            get
            {
                return _unauthorizedPageContent;
            }
        }
    }
}
