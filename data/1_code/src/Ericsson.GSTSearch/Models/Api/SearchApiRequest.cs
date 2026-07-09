using System;
using System.Linq;
using Newtonsoft.Json;

namespace Ericsson.GstSearch.Models.Api;

[Serializable]
public class SearchApiRequest
{
    [JsonProperty("q")]
    public string Query { get; set; }

    [JsonProperty("app")]
    public string Application { get; set; }

    [JsonProperty("user")]
    public string User { get; set; }

    [JsonProperty("userToken")]
    public string UserToken { get; set; }

    [JsonProperty("clickService")]
    public bool IsClickService { get; set; }
    
    [JsonProperty("optionalSearchFields")]
    public OptionalSearchFieldsApiRequest OptionalSearchFields { get; set; } = new();
}

[Serializable]
[JsonConverter(typeof(OptionalSearchFieldsApiRequestConverter))]
public class OptionalSearchFieldsApiRequest
{
    public const string HitsPropertyName = "hits";
    public const string OffsetPropertyName = "offset";
    public const string CriteriaPropertyName = "criteria";
    public const string SortPropertyName = "sort";
    public const string SignumPropertyName = "signum";
    public const string CollapseSecondaryPropertyName = "collapseSecondary";
    public const string TimeOfSearchPropertyName = "timeOfSearch";
    public const string SourcesPropertyName = "facet_source";
    public const string CategoriesPropertyName = "facet_ericssoncom_category";
    public const string ContentTypePropertyName = "facet_econtenttype";
    public const string CountryCodePropertyName = "facet_country_code";
    
    [JsonProperty(HitsPropertyName)]
    public string Hits { get; set; }

    [JsonProperty(OffsetPropertyName)]
    public string OffSet { get; set; }

    [JsonProperty(CriteriaPropertyName)]
    public string Criteria { get; set; }

    [JsonProperty(SortPropertyName)]
    public string Sort { get; set; }

    [JsonProperty(SignumPropertyName)]
    public string Signum { get; set; }
    
    [JsonProperty(CollapseSecondaryPropertyName)]
    public string CollapseSecondary { get; set; }
    
    [JsonProperty(TimeOfSearchPropertyName)]
    public string TimeOfSearch { get; set; }

    [JsonProperty(SourcesPropertyName)]
    public string Sources { get; set; }

    [JsonProperty(CategoriesPropertyName)]
    public string Categories { get; set; }

    [JsonProperty(ContentTypePropertyName)]
    public string ContentType { get; set; }
    
    [JsonProperty(CountryCodePropertyName)]
    public string CountryCode { get; set; }
}

public class OptionalSearchFieldsApiRequestConverter : JsonConverter<OptionalSearchFieldsApiRequest>
{
    public override void WriteJson(JsonWriter writer, OptionalSearchFieldsApiRequest value, JsonSerializer serializer)
    {
        writer.WriteStartObject();

        if (!string.IsNullOrEmpty(value.Hits))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.HitsPropertyName); 
            writer.WriteValue(value.Hits);
        }

        if (!string.IsNullOrEmpty(value.OffSet))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.OffsetPropertyName); 
            writer.WriteValue(value.OffSet);
        }
        
        if (!string.IsNullOrEmpty(value.Criteria))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.CriteriaPropertyName); 
            writer.WriteValue(value.Criteria);
        }
        
        if (!string.IsNullOrEmpty(value.Sort))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.SortPropertyName); 
            writer.WriteValue(value.Sort);
        }
        
        if (!string.IsNullOrEmpty(value.Signum))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.SignumPropertyName); 
            writer.WriteValue(value.Signum);
        }
        
        if (!string.IsNullOrEmpty(value.CollapseSecondary))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.CollapseSecondaryPropertyName); 
            writer.WriteValue(value.CollapseSecondary);
        }
        
        if (!string.IsNullOrEmpty(value.TimeOfSearch))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.TimeOfSearchPropertyName); 
            writer.WriteValue(value.TimeOfSearch);
        }

        if (!string.IsNullOrEmpty(value.Sources))
        {
            foreach (var source in value.Sources.Split([','], StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()))
            {
                writer.WritePropertyName(OptionalSearchFieldsApiRequest.SourcesPropertyName);
                writer.WriteValue(source);
            }
        }

        if (!string.IsNullOrEmpty(value.Categories))
        {
            foreach (var category in value.Categories.Split([','], StringSplitOptions.RemoveEmptyEntries)
                         .Select(s => s.Trim()))
            {
                writer.WritePropertyName(OptionalSearchFieldsApiRequest.CategoriesPropertyName); 
                writer.WriteValue(category);
            }
        }

        if (!string.IsNullOrEmpty(value.ContentType))
        {
            foreach (var contentType in value.ContentType.Split([','], StringSplitOptions.RemoveEmptyEntries)
                         .Select(s => s.Trim()))
            {
                writer.WritePropertyName(OptionalSearchFieldsApiRequest.ContentTypePropertyName); 
                writer.WriteValue(contentType);
            }   
        }

        if (!string.IsNullOrEmpty(value.CountryCode))
        {
            writer.WritePropertyName(OptionalSearchFieldsApiRequest.CountryCodePropertyName); 
            writer.WriteValue(value.CountryCode);
        }

        writer.WriteEndObject();
    }

    public override OptionalSearchFieldsApiRequest ReadJson(JsonReader reader, Type objectType, OptionalSearchFieldsApiRequest existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        // Implement if deserialization is needed
        throw new NotImplementedException();
    }
}