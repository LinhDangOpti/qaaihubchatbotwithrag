namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices
{
    public class GetMyCommunitiesFeedInput
    {
        public string InternalEmail { get; set; }
        public string MsalAccountId { get; set; }
    }
}