using Newtonsoft.Json;
using System;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels
{
    /// <summary>
    /// EriDoc document details
    /// </summary>
    public class EriDocDocumentDetailsResponse
    {
        [JsonProperty("properties")]
        public EriDocDocumentProperties Properties { get; set; }

        public bool IsAllowedToPublish()
        {
            if (Properties.ExternalConfidentialityLabel.Equals("Public", StringComparison.InvariantCultureIgnoreCase) &&
                Properties.ConfidentialityClass.Equals("Open", StringComparison.InvariantCultureIgnoreCase))
                return true;

            return false;
        }
    }

    public class EriDocDocumentProperties
    {
        [JsonProperty("i_chronicle_id")]
        public string ObjectId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("eri_conf_class")]
        public string ConfidentialityClass { get; set; }

        [JsonProperty("eri_ext_conf")]
        public string ExternalConfidentialityLabel { get; set; }

        [JsonProperty("revision")]
        public string Revision { get; set; }

        [JsonProperty("r_full_content_size")]
        public long ContentSize { get; set; }

        [JsonProperty("doc_no_chk")]
        public string DocumentNo { get; set; }

        [JsonProperty("eri_modify_date")]
        public DateTime ModifyDate { get; set; }

        [JsonProperty("approved_date")]
        public DateTime ApprovedDate { get; set; }

        [JsonProperty("prepared_date")]
        public DateTime PreparedDate { get; set; }
    }
}