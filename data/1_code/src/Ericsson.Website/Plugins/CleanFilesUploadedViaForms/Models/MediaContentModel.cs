using System;

namespace Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Models
{
    public class MediaContentModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string FileExtension { get; set; }
        public string UploadBy { get; set; }
        public DateTime? UploadedDate { get; set; }
        public string EditLink { get; set; }
        public string Link { get; set; }
        public string Site { get; set; }
    }
}