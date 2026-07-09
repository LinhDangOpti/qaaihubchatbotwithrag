using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using EPiServer.Core;
using Ericsson.Core.Models.EpiQueries;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Ericsson.Website.Reports.ContentMailOwner.Models.Request
{
    public class MailOwnerSearchRequest
    {
        [BindRequired]
        public ContentReference Root { get; set; }

        public PageSortDirection SortDirection { get; set; } = PageSortDirection.Descending;

        /// <summary>The page size</summary>
        public int PageSize { get; set; } = 10;

        /// <summary>The page number</summary>
        public int PageNumber { get; set; } = 1;

        public SortColumn OrderBy { get; set; }

        public DateTime? StartDate { get; set; }

        /// <summary>End date</summary>
        public DateTime? StopDate { get; set; }
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SortColumn
    {
        [EnumMember(Value = nameof(PageName))]
        PageName = PageQuerySortColumn.PageName,

        [EnumMember(Value = nameof(Saved))]
        Saved = PageQuerySortColumn.Saved,
    }
}
