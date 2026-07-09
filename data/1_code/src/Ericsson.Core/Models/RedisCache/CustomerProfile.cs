using System;

namespace Ericsson.Core.Models.RedisCache
{
    public class CustomerProfile
    {
        public string AccountId { get; set; }
        public string NOPId { get; set; }
        public string MarketId { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime TimeSpan { get; set; }

        public CustomerProfile(string accountId, string nopId, string marketId, string lastModifiedBy, DateTime timeSpan)
        {
            AccountId = accountId;
            NOPId = nopId;
            MarketId = marketId;
            LastModifiedBy = lastModifiedBy;
            TimeSpan = timeSpan;
        }
    }

    public struct LastModifiedBy
    {
        public const string Dotcom = "Dotcom";
        public const string UserAmin = "UserAdmin";
    }
}
