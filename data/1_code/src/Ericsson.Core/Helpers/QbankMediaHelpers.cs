using QBankApi.Model;
using System;
using System.Linq;
using System.Xml;
using Ericsson.Core.Models.StructuredData;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.WebApi.Models.Kaltura;
using System.Globalization;

namespace Ericsson.Core.Helpers
{
    public static class QbankMediaHelpers
    {
        private const string METADATA_IMAGE_WIDTH = "QBankImageWidth";
        private const string METADATA_IMAGE_HEIGHT = "QBankImageHeight";
        private const int TEMPLATEID_16_9 = 8;
        private const int EPISERVER_SITE_ID = 7;

        public static Tuple<int, int> GetOriginalSizes(this MediaResponse media)
        {
            if (media == null)
            {
                return new Tuple<int, int>(0, 0);
            }

            return media.Metadata
                .Where(x => x.Data.ContainsKey(METADATA_IMAGE_HEIGHT) && x.Data.ContainsKey(METADATA_IMAGE_WIDTH))
                .Select(x =>
                {
                    return new Tuple<int, int>(Convert.ToInt32(x.Data[METADATA_IMAGE_WIDTH]), Convert.ToInt32(x.Data[METADATA_IMAGE_HEIGHT]));
                })
                .FirstOrDefault();
        }

        public static DeploymentFile GetRemoteFile(this MediaResponse media)
        {
            // Same ImageTemplateId can be hosted in multiple sites, hence two loops.
            DeploymentFile originalTemplate = media?.DeployedFiles?
                .Where(x => x.ImageTemplateId == null && x.DeploymentSiteId == EPISERVER_SITE_ID)
                .FirstOrDefault();
            DeploymentFile sixteenByNineTemplate = media?.DeployedFiles?
                .Where(x => x.ImageTemplateId == TEMPLATEID_16_9 && x.DeploymentSiteId == EPISERVER_SITE_ID)
                .FirstOrDefault();
           return originalTemplate ?? sixteenByNineTemplate;
        }

        public static QbankKalturaInfo GetKalturaInfo(this MediaResponse media)
        {
            var propSet = media.PropertySets.FirstOrDefault(x => string.Equals("Kaltura info", x.Name, StringComparison.OrdinalIgnoreCase));
            if (propSet == null)
            {
                return null;
            }

            QbankKalturaInfo kalturaInfo = new();
            foreach (PropertyResponse prop in propSet.Properties)
            {
                if (prop.PropertyType.SystemName == "kalturaid")
                {
                    kalturaInfo.KalturaId = prop.GetValue<string>();
                }
                else if (prop.PropertyType.SystemName == "kaltura_thumb")
                {
                    kalturaInfo.Thumbnail = prop.GetValue<string>();
                }
                else if (prop.PropertyType.SystemName == "kaltura_dataurl")
                {
                    kalturaInfo.DataUrl = prop.GetValue<string>();
                }
                else if (prop.PropertyType.SystemName == "kaltura_download_url")
                {
                    kalturaInfo.DownloadUrl = prop.GetValue<string>();
                }
            }

            return kalturaInfo;
        }
        
        public static SchemaVideo ToVideoSchema(this KalturaMediaEntry entry, VideoDataModel videoData, string thumbnailUrl = null)
        {
            if (entry == null || videoData == null)
                return null;

            if (string.IsNullOrEmpty(entry.Name) && entry.Duration <= 0)
                return null;
            
            return new SchemaVideo
            {
                Name = entry.Name,
                Description = entry.Description,
                UploadDate = DateTimeOffset.FromUnixTimeSeconds(entry.CreatedAt).DateTime,
                Duration = XmlConvert.ToString(TimeSpan.FromSeconds(entry.Duration)),
                ThumbnailUrl = !string.IsNullOrEmpty(thumbnailUrl) ? [thumbnailUrl] : [entry.ThumbnailUrl],
                ContentUrl = videoData.DownloadUrl.AbsoluteUri
            };
        }
        
        public static SchemaVideo ToVideoSchema(this YoutubeMetadataModel metadata, string youtubeUrl)
        {
            if (metadata == null || string.IsNullOrEmpty(youtubeUrl))
                return null;

            if (string.IsNullOrEmpty(metadata.Title) && string.IsNullOrEmpty(metadata.Duration))
                return null;

            DateTime.TryParse(metadata.UploadDate, CultureInfo.InvariantCulture, 
                DateTimeStyles.None, out var uploadDate);

            return new SchemaVideo
            {
                Name = metadata.Title,
                Description = metadata.Description,
                UploadDate = uploadDate,
                Duration = metadata.Duration,
                ThumbnailUrl = !string.IsNullOrEmpty(metadata.ThumbnailUrl) 
                    ? [metadata.ThumbnailUrl] 
                    : null,
                ContentUrl = youtubeUrl
            };
        }
    }
}
