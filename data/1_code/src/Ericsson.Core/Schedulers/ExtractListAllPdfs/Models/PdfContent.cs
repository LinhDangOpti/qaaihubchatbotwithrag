using System;

namespace Ericsson.Core.Schedulers.ExtractListAllPdfs.Models
{
    public class PdfContent
    {
        public int BlockId { get; set; }
        public string BlockName { get; set; }
        public string BlockType { get; set; }
        public string UserName { get; set; }
        public DateTime? UploadedDate { get; set; }
        public string Url { get; set; }
        public bool HaveReference { get; set; }
        public bool IndexingDisabled { get; set; }
    }
}