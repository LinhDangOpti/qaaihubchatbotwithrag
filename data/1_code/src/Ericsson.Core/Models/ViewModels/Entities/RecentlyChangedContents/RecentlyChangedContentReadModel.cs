#nullable enable

using System;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Services.Interfaces.Logging;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents
{
    public class RecentlyChangedContentReadModel
    {
        public long Id { get; set; }

        public string ContentId { get; set; } = null!;
        
        public ContentReference ContentLink { get; set; } = ContentReference.EmptyReference;

        public string EditBy { get; set; } = null!;

        public string LanguageCode { get; set; } = null!;

        public DateTimeOffset CreatedAtUtc { get; set; }
        
        public DateTime LastModifiedDateUtc { get; set; }
        
        public DateTime VersionSavedTimeUtc { get; set; }
        
        public string? ModifiedBlockId { get; set; }

        public ContentEventType ContentEventType { get; set; }

        public ContentDeviceType TriggerDevice { get; set; }
        
        public ContentType ContentType { get; set; }

        public string? ExtendData { get; set; }

        private RecentlyChangeExtendData? _recentlyChangeExtendData;

        public RecentlyChangeExtendData RecentlyChangeExtendData
        {
            get
            {
                if (_recentlyChangeExtendData != null)
                {
                    return _recentlyChangeExtendData;
                }
                try
                {
                    if (!string.IsNullOrWhiteSpace(ExtendData))
                    {
                        _recentlyChangeExtendData =
                            JsonConvert.DeserializeObject<RecentlyChangeExtendData>(ExtendData);
                    }
                }
                catch (Exception e)
                {
                    ServiceLocator.Current.GetInstance<IWebsiteLogger>()
                        .Error(e, $"Get extend data {ContentId} {CreatedAtUtc} error");
                }
                finally
                {
                    _recentlyChangeExtendData = new RecentlyChangeExtendData();
                }
                return _recentlyChangeExtendData;
            }
        }
    }

}
