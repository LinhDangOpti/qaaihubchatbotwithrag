using Newtonsoft.Json;

namespace Ericsson.Tools.PortfolioFaker.Models.API;

[Serializable]
public class EridocDocumentDetailFakerApiModel
{
    public string Name { get; set; }
    
    public string Type { get; set; }

    public string Definition { get; set; }

    public EridocDocumentPropertyFakerApiModel Properties { get; set; }

    public EridocDocumentDetailFakerApiModel()
    {
        Name = "object";
        Type = "eri_wg_doc";
        Definition = "https://erid2rest-t1.internal.ericsson.com/d2rest/repositories/eridoca/types/eri_wg_doc";
        Properties = new EridocDocumentPropertyFakerApiModel
        {
            ConfidentialityClass = "Open",
            ExternalConfidentialityLabel = "Public",
        };
    }
}

[Serializable]
public class EridocDocumentPropertyFakerApiModel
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
    public string ModifyDate { get; set; }

    [JsonProperty("approved_date")]
    public string ApprovedDate { get; set; }

    [JsonProperty("prepared_date")]
    public string PreparedDate { get; set; }
}