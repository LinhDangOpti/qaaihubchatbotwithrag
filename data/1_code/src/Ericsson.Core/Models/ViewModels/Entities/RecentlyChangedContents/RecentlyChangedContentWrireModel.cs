#nullable enable

using System;
using System.Globalization;
using EnumsNET;
using EPiServer.Core;
using Ericsson.Core.Business.RecentlyChangedContent;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents
{
    public class RecentlyChangedContentWriteModel
    {
        public long Id { get; set; }

        public string ContentId { get; set; } = null!;

        public string LanguageCode { get; set; } = null!;

        public string EditBy { get; set; } = null!;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime LastModifiedDateUtc { get; set; }

        public DateTime VersionSavedTimeUtc { get; set; }

        public string? ModifiedBlockId { get; set; }

        public ContentEventType ContentEventType { get; set; }

        public ContentDeviceType TriggerDevice { get; set; }

        public ContentType ContentType { get; set; }

        public string? ExtendData { get; set; }

        public override string ToString()
        {
            return
                $"contentId : {ContentId} lang: {LanguageCode}, createdAt: {CreatedAtUtc}, event-type: {ContentEventType.AsString()}, device: {TriggerDevice.AsString()}";
        }

        public static RecentlyChangedContentWriteModel FromContent(IContent content, ContentEventType contentEventType,
            ContentDeviceType contentDeviceType, DateTime createdTimeUtc, DateTime lastModifiedDateUtc, string changeBy,
            string? modifiedBlockId = null, object? extendData = null)
        {
            var changeTrackable = content as IChangeTrackable;
            var result = new RecentlyChangedContentWriteModel()
            {
                ContentId = content.ContentLink.ToString(),
                LanguageCode = content is ILocalizable localizable
                    ? localizable.Language.TwoLetterISOLanguageName
                    : CultureInfo.CurrentCulture.TwoLetterISOLanguageName,
                CreatedAtUtc = createdTimeUtc,
                LastModifiedDateUtc = lastModifiedDateUtc,
                VersionSavedTimeUtc = changeTrackable!.Saved.ToUniversalTime(),
                ContentEventType = contentEventType,
                TriggerDevice = contentDeviceType,
                EditBy = changeBy,
                ModifiedBlockId = modifiedBlockId,
                ContentType = content is PageData ? ContentType.Page : ContentType.Block,
                ExtendData = extendData != null ? JsonConvert.SerializeObject(extendData) : null
            };

            return result;
        }
    }
}