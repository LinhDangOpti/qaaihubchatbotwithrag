using Qbank.Connector.Core.Utils.Models;

namespace Ericsson.Core.Services.Interfaces.QbankApiServices
{
    public sealed class GeometryDefinitionMediaResponse
    {
        public int MediaId { get; set; }

        public string ObjectId { get; set; }

        public bool HasThumb { get; set; }

        public MediaType Class { get; set; }

        public string Title { get; set; }
    }
}
