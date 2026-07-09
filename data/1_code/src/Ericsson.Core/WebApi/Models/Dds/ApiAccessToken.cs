using System;
using EPiServer.Data.Dynamic;
using Ericsson.Core.Models.Dds;

namespace Ericsson.Core.WebApi.Models.Dds
{
    /// <summary>
    /// Model class for API access token stored in DDS
    /// </summary>
    /// <seealso cref="Ericsson.Core.Models.Dds.BaseDynamicDataModel" />
    [EPiServerDataStore(AutomaticallyRemapStore = true)]
    public class ApiAccessToken: BaseDynamicDataModel
    {

        public string TokenName { get; set; }

        public string TokenValue { get; set; }

        public DateTime ExpireDate { get; set; }
        
        public DateTime CreatedTime { get; set; }
    }
}
