using System;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis
{
    public class CommunitySiteResponseModel
    {
        public string Editor { get; set; }
        public Uri EditorImageUrl { get; set; }
        public string Email { get; set; }
        public long Id { get; set; }
        public bool IsRead { get; set; }
        public string LogoText { get; set; }
        public int Selected { get; set; }
        public int Shortorder { get; set; }
        public Uri SpoImageUrl { get; set; }
        public string Title { get; set; }
        public DateTime? Updated_Date { get; set; }
        public string WebTemplate { get; set; }
        public Uri WebUrl { get; set; }
    }
}