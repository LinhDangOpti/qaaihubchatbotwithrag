using System;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Schedulers.RemoveOldUsers.Models;

namespace Ericsson.Website.Reports.LastLoggedInUsers.ViewModels
{
    public class LastLoginSetting
    {
        [Required]
        public int MaxDaysIntervalFromNow { get; set; }

        [Required]
        public DateTime KeepUserFrom { get; set; }

        public static LastLoginSetting FromStore(LastLoginUserSettingStore lastLoginUserSettingStore)
        {
            return new LastLoginSetting()
            {
                MaxDaysIntervalFromNow = lastLoginUserSettingStore.MaxDaysIntervalFromNow,
                KeepUserFrom = lastLoginUserSettingStore.KeepUserFrom
            };
        }

        public static LastLoginUserSettingStore ToStore(LastLoginSetting lastLoginSetting)
        {
            return new LastLoginUserSettingStore()
            {
                MaxDaysIntervalFromNow = lastLoginSetting.MaxDaysIntervalFromNow,
                KeepUserFrom = lastLoginSetting.KeepUserFrom
            };
        }
    }
}
