using System;
using EPiServer.Data;
using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Schedulers.RemoveOldUsers.Models
{
    [EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
    public class LastLoginUserSettingStore
    {
        public Identity Id { get; set; }

        public int MaxDaysIntervalFromNow { get; set; } = 365;

        public DateTime KeepUserFrom { get; set; } = DateTime.Now.AddDays(365);
    }
}
