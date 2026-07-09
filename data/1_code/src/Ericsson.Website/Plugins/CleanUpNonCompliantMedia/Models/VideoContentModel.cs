using System;

namespace Ericsson.Website.Plugins.CleanUpNonCompliantMedia.Models
{
    public class VideoContentModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string FileExtension { get; set; }
        public string UploadBy { get; set; }
        public DateTime? UploadedDate { get; set; }
        public string Url { get; set; }
        public string Site { get; set; }
    }
}