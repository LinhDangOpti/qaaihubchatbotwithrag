using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using EPiServer.Core;

namespace Ericsson.Website.Reports.ContentMailOwner.Models.Response
{
    public class MailOwnerReportResponse
    {
        public IEnumerable<MailOwnerReportDetail> Items { get; set; }

        public int Total { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }
    }

    public class MailOwnerReportDetail
    {
        [JsonIgnore]
        public ContentReference ContentReference { get; set; }
        public string Id => ContentReference.ID.ToString();

        public string PageName { get; set; }

        public string EditUrl { get; set; }

        public string ViewUrl { get; set; }

        [JsonIgnore]
        public DateTime Saved { get; set; }

        public string LastChangedFullFormat => Saved.ToString("MM/dd/yyyy hh:mm:ss tt");

        public string LastChanged => Saved.ToShortDateString();

        public string Language { get; set; }

        public string MailOwner { get; set; }

        public IEnumerable<MailOwnerReportDetail> PagesVersion { get; set; }

    }
}
