using System;
using System.Collections.Generic;
using Ericsson.GstSearch.Json;
using Newtonsoft.Json;

namespace Ericsson.GstSearch.Models
{
    public class SearchResponse
    {
        [JsonProperty("stats")]
        public Stats Stats { get; set; }

        [JsonProperty("documentList")]
        public DocumentList DocumentList { get; set; }

        [JsonProperty("facets")]
        public IList<Facet> Facets { get; set; }

        [JsonProperty("spell")]
        public Spell Spell { get; set; }

        [JsonProperty("quicklinks")]
        public Quicklinks Quicklinks { get; set; }

        [JsonProperty("errorMessages")]
        public IList<ErrorMessage> ErrorMessages { get; set; }
    }

    public class Stats
    {
        [JsonProperty("totalHits")]
        public int TotalHits { get; set; }

        [JsonProperty("searchEngineTimeInMillis")]
        public int SearchEngineTimeInMillis { get; set; }

        [JsonProperty("searchEngineRoundTripTimeInMillis")]
        public int SearchEngineRoundTripTimeInMillis { get; set; }

        [JsonProperty("searchProcessingTimeInMillis")]
        public int SearchProcessingTimeInMillis { get; set; }
    }

    public class Document
    {
        [JsonProperty("_clickurl")]
        public string ClickUrl { get; set; }

        [JsonProperty("_id")]
        public string Id { get; set; }

        [JsonProperty("_type")]
        public string ScopeType { get; set; }

        [JsonProperty("abstract")]
        public string Abstract { get; set; }

        [JsonProperty("container_id")]
        public string ContainerId { get; set; }

        [JsonProperty("container_name")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> ContainerName { get; set; }

        [JsonProperty("container_uri")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> ContainerUri { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("date_created")]
        public DateTime DateCreated { get; set; }

        [JsonProperty("date_modified")]
        public DateTime DateModified { get; set; }

        [JsonProperty("document_name")]
        public string DocumentType { get; set; }

        [JsonProperty("document_number_base")]
        public string DocumentNumber { get; set; }

        [JsonProperty("cpi_libtit")]
        public string Library { get; set; }

        [JsonProperty("document_priority")]
        public string DocumentPriority { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("keywords")]
        public string Keywords { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("links")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> Links { get; set; }

        [JsonProperty("subject")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> Subjects { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("type")]
        public string ContentType { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("cpi_uri")]
        public string CpiUri { get; set; }

        [JsonProperty("uri_tree")]
        public string UriTree { get; set; }

        [JsonProperty("ericssoncom_category")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> PageCategories { get; set; }

        [JsonProperty("ericssoncom_hashtag")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> Hashtags { get; set; }

        [JsonProperty("ericssoncom_dcterms_identifier")]
        public string DctermsIdentifier { get; set; }

        [JsonProperty("ericssoncom_dcterms_type")]
        public string DctermsType { get; set; }

        [JsonProperty("ericssoncom_og_image")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> OgImage { get; set; }

        [JsonProperty("ericssoncom_pageid")]
        public string PageId { get; set; }
    }

    public class LinkDocument
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("cpi_uri")]
        public string CpiUri { get; set; }

        [JsonProperty("uri_tree")]
        public string UriTree { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("links")]
        [JsonConverter(typeof(StringListConverter<string>))]
        public IList<string> Links { get; set; }
    }

    public class NextPage
    {

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("selected")]
        public bool Selected { get; set; }

        [JsonProperty("query")]
        public string Query { get; set; }
    }

    public class Page
    {

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("selected")]
        public bool Selected { get; set; }

        [JsonProperty("query")]
        public string Query { get; set; }
    }

    public class Pagination
    {

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("hitsPerPage")]
        public int HitsPerPage { get; set; }

        [JsonProperty("firstPage")]
        public object FirstPage { get; set; }

        [JsonProperty("previousPage")]
        public object PreviousPage { get; set; }

        [JsonProperty("nextPage")]
        public NextPage NextPage { get; set; }

        [JsonProperty("pages")]
        public IList<Page> Pages { get; set; }
    }

    public class SortOption
    {
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("selected")]
        public bool Selected { get; set; }

        [JsonProperty("query")]
        public string Query { get; set; }
    }

    public class DocumentList
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("numberOfHits")]
        public int NumberOfHits { get; set; }

        [JsonProperty("documents")]
        public IList<Document> Documents { get; set; }

        [JsonProperty("pagination")]
        public Pagination Pagination { get; set; }

        [JsonProperty("sortOptions")]
        public IList<SortOption> SortOptions { get; set; }
    }

    public class Filter
    {
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("selected")]
        public bool Selected { get; set; }

        [JsonProperty("query")]
        public string Query { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("children")]
        public IList<object> Children { get; set; }
    }

    public class Facet
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("selectionType")]
        public string SelectionType { get; set; }

        [JsonProperty("multipleLevels")]
        public bool MultipleLevels { get; set; }

        [JsonProperty("filters")]
        public IList<Filter> Filters { get; set; }
    }

    public class Spell
    {

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("suggestions")]
        public IList<object> Suggestions { get; set; }
    }

    public class Quicklinks
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("numberOfHits")]
        public int NumberOfHits { get; set; }

        [JsonProperty("documents")]
        public IList<LinkDocument> Documents { get; set; }

        [JsonProperty("pagination")]
        public object Pagination { get; set; }

        [JsonProperty("sortOptions")]
        public IList<object> SortOptions { get; set; }
    }

    /// <summary>
    /// This used for both critical error (a JSON error message instead of a search result)
    /// and non critical errors (are communicated as part of the search result)
    /// </summary>
    public class ErrorMessage
    {
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("httpStatus")]
        public int HttpStatus { get; set; }

        [JsonProperty("cause")]
        public string Cause { get; set; }

        [JsonProperty("causeMessage")]
        public string CauseMessage { get; set; }
    }
}