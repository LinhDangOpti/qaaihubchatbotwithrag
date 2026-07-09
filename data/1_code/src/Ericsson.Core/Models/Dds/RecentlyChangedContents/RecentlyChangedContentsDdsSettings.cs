using EPiServer.Data;
using EPiServer.Data.Dynamic;
using Ericsson.Core.Business.RecentlyChangedContent;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Dds.RecentlyChangedContents
{
    /// <summary>
    /// recently changed contents mechanism saving setting
    /// </summary>
    [EPiServerDataStore(AutomaticallyRemapStore = true, AutomaticallyCreateStore = true)]
    public class RecentlyChangedContentsDdsSettings
    {
        public Identity Id { get; set; }

        /// <summary>
        /// Disable recently change content service, stop saving content to table
        /// </summary>
        public bool IsDisabled { get; set; }

        /// <summary>
        /// Total hours to keep recently changed content in table
        /// </summary>
        public int TotalHoursToKeepItem { get; set; }

        /// <summary>
        /// available types that content can be store to table (Published, Saved...)
        /// </summary>
        public List<ContentEventType> EnableEventTypes { get; set; }

        /// <summary>
        /// Available device that changed content can be stored information in database (Client, Job...)
        /// </summary>
        public List<ContentDeviceType> EnableDeviceTypes { get; set; }

        public int? MaxRetriesCountForJob { get; set; } = int.MaxValue;

        public static RecentlyChangedContentsDdsSettings Default()
        {
            return new RecentlyChangedContentsDdsSettings
            {
                TotalHoursToKeepItem = 24,
                EnableDeviceTypes = new() {ContentDeviceType.Client},
                EnableEventTypes = new() {ContentEventType.Published},
            };
        }
    }

}