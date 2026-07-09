using System;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;

namespace Ericsson.Core.Models.Pages.ProductPageComponents
{
    public class EriDoc
    {
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Document number")]
        public string DocumentNumber { get; set; }

        [Display(Name = "Document type")]
        public string DocumentType { get; set; }

        [Display(Name = "Format")]
        public string Format { get; set; }

        [Display(Name = "ObjectId")]
        public string ObjectId { get; set; }

        [Display(Name = "Revision")]
        public string Revision { get; set; }

        [Display(Name = "Size")]
        public long Size { get; set; }

        [Display(Name = "File")]
        public ContentReference File { get; set; }

        [Display(Name = "Modify date")]
        public DateTime ModifyDate { get; set; }

        [ScaffoldColumn(true)]
        public DateTime ApprovedDate { get; set; }

        [ScaffoldColumn(true)]
        public DateTime PreparedDate { get; set; }

        [ScaffoldColumn(true)]
        public string Title { get; set; }

        [ScaffoldColumn(true)]
        public string FileName { get; set; }
    }
}