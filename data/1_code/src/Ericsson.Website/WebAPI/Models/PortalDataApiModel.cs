using System.Net;

namespace Ericsson.Website.WebApi.Models
{
    /// <summary>
    /// Base class for all extranet web api model
    /// </summary>
    public abstract class PortalDataApiModel : WebApiModel
    {
        public HttpStatusCode StatusCode { get; set; }
    }

    public class PortalDataApiModel<T> : PortalDataApiModel
    {
        public T Data { get; set; }
    }
}