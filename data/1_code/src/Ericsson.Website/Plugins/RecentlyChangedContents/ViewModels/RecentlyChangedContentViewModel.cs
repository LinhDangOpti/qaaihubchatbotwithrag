using System;
using System.Collections.Generic;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Models.Dds.RecentlyChangedContents;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Website.Plugins.RecentlyChangedContents.ViewModels
{
    public class RecentlyChangeSettingsModel
    {
        public int TotalHoursToKeepItem { get; set; }

        public bool IsDisabled { get; set; }

        public List<ContentEventType> EnableEventTypes { get; set; }

        public List<ContentDeviceType> EnableDeviceTypes { get; set; }
        
        public int MaxRetriesCountForJob { get; set; } 

        public static RecentlyChangedContentsDdsSettings CreateSettings(RecentlyChangeSettingsModel viewModel)
        {
            return new RecentlyChangedContentsDdsSettings
            {
                EnableDeviceTypes = viewModel.EnableDeviceTypes,
                EnableEventTypes = viewModel.EnableEventTypes,
                TotalHoursToKeepItem = viewModel.TotalHoursToKeepItem,
                IsDisabled = viewModel.IsDisabled,
                MaxRetriesCountForJob = viewModel.MaxRetriesCountForJob
            };
        }

        public static RecentlyChangeSettingsModel FromSettings(RecentlyChangedContentsDdsSettings settings)
        {
            return new RecentlyChangeSettingsModel
            {
                EnableDeviceTypes = settings.EnableDeviceTypes,
                EnableEventTypes = settings.EnableEventTypes,
                TotalHoursToKeepItem = settings.TotalHoursToKeepItem,
                IsDisabled = settings.IsDisabled,
                MaxRetriesCountForJob = settings.MaxRetriesCountForJob ?? int.MaxValue
            };
        }
    }

    public class RecentlyChangedContentViewModel
    {
        public IList<BaseJobExecutionInfoStore> JobRetryOnErrorStores { get; set; }

        public RecentlyChangeSettingsModel RecentlyChangeSettingsModel { get; set; }
    }
}