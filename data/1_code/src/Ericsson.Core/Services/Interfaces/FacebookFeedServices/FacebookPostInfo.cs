using System;

namespace Ericsson.Core.Services.Interfaces.FacebookFeedServices
{
    public class FacebookPostInfo
    {
        public string AccountName { get; set; }
        public string PostId { get; set; }
        public string PostStory { get; set; }
        public string PostMessage { get; set; }
        public string PostPicture { get; set; }
        public string CreatedDateTime { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }

        public string FormattedDate
        {
            get
            {
                DateTime createdDate;
                if (DateTime.TryParse(CreatedDateTime, out createdDate))
                {
                    return createdDate.ToString(Global.DateTimeFormats.DateOnlyFormat);
                }

                return CreatedDateTime;
            }
        }

    }
}