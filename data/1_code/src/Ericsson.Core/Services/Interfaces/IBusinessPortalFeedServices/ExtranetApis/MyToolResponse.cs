namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis
{
    public class MyToolResponse
    {
        public int SystemId { get; set; }
        public string Name { get; set; }
        public string Link { get; set; }
        public string LinkTitle { get; set; }
        public int GroupId { get; set; }
        public int? CategoryId { get; set; }
        public string Description { get; set; }
        public string DisplayType { get; set; }
        public string IdmActive { get; set; }
    }
}