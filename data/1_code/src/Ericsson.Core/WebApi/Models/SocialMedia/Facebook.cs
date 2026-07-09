using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Ericsson.Core.WebApi.Models.SocialMedia
{
    [DataContract]
    public class FacebookPostData
    {
        [DataMember(Name = "message")]
        public string Message { get; set; }
        [DataMember(Name = "created_time")]
        public string CreatedTime { get; set; }
        [DataMember(Name = "id")]
        public string Id { get; set; }
        [DataMember(Name = "story")]
        public string Story { get; set; }
    }

    [DataContract]
    public class Paging
    {
        [DataMember(Name = "previous")]
        public string Previous { get; set; }
        [DataMember(Name = "next")]
        public string Next { get; set; }
    }

    [DataContract]
    public class Posts
    {
        [DataMember(Name = "data")]
        public List<FacebookPostData> Data { get; set; }
        [DataMember(Name = "paging")]
        public Paging Paging { get; set; }
    }

    [DataContract]
    public class FacebookFeedData
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }
        [DataMember(Name = "posts")]
        public Posts Posts { get; set; }
        [DataMember(Name = "id")]
        public string Id { get; set; }
    }
}
