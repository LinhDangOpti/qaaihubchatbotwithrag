using EPiServer.Core;
using Ericsson.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Ericsson.Core.WebApi.Models.Kaltura;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels
{
    public class VideoDataModel
    {
        public VideoDataModel(string videoEntry, bool isHeroBackgroundVideo = false)
        {
            IsHeroBackgroundVideo = isHeroBackgroundVideo;
            ExtraData = new Dictionary<string, string>();
            EntryId = videoEntry;
        }

        public ContentReference TargetPage { get; set; }

        public Dictionary<string, string> ExtraData { get; set; }

        private string _videoProvider = null;
        private string _youtubeId;
        public string VideoProvider
        {
            get
            {
                if (_videoProvider == null)
                {
                    //https://youtu.be/_FnAFH5J8Uo
                    //https://www.youtube.com/watch?v=MmX2SI8_xtE
                    //www.youtube.com/embed/uT0hEO7QPd4
                    //https://YOUTU.be/ROF-tNoFN2c
                    _videoProvider = string.IsNullOrEmpty(EntryId) ? string.Empty :
                    Regex.IsMatch(EntryId, "(https?:\\/\\/)?(youtu\\.be\\/|youtube\\.com\\/)",
                    RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase) ? "youtube" : "kaltura";
                    //Regex.IsMatch(EntryId, "https?:\\/\\/youtu") ? "youtube" : "kaltura";
                }

                return _videoProvider;
            }
        }

        public int PartnerId { get; set; }
        public int UiConfId { get; set; }

        /// <summary>
        /// Gets or sets the hero block background video player ID.
        /// </summary>
        /// <value>
        /// The hero the hero block background video player ID.
        /// </value>
        public int HeroVideoUiConfId { get; set; }

        public bool IsHeroBackgroundVideo { get; set; }

        public string EntryId { get; set; }

        public string AdditionalScriptUrl
        {
            get
            {
                
                return IsKalturaProvider ? string.Format("//cdnapisec.kaltura.com/p/{0}/embedPlaykitJs/uiconf_id/{1}",
                    PartnerId, IsHeroBackgroundVideo ? HeroVideoUiConfId : UiConfId) : string.Empty;
            }
        }

        public string VideoFileUrl
        {
            get
            {
                return IsKalturaProvider ? string.Format("//www.kaltura.com/p/{0}/sp/0/playManifest/entryId/{1}/format/applehttp/protocol/http/flavorParamId/{2}/video.mp4",
                    PartnerId, EntryId, IsHeroBackgroundVideo ? HeroVideoUiConfId : UiConfId) : string.Empty;
            }
        }

        public string YoutubeUrl
        {
            get
            {
                return string.IsNullOrWhiteSpace(EntryId) && IsKalturaProvider ? string.Empty : EntryId;
            }
        }

        public string YoutubeID
        {
            get
            {
                if (_youtubeId == null && !string.IsNullOrWhiteSpace(YoutubeUrl))
                {
                    _youtubeId = UrlHelpers.GetYoutubeIdFromUrl(YoutubeUrl);
                }
                return _youtubeId;
            }
        }

        public bool IsKalturaProvider
        {
            get
            {
                return this.VideoProvider.Equals("kaltura", StringComparison.InvariantCultureIgnoreCase);
            }
        }

        public bool IsAudio { get; set; }
        public Uri DownloadUrl => IsKalturaProvider ? new Uri($"https://cdnapisec.kaltura.com/p/{PartnerId}/sp/0/playManifest/entryId/{EntryId}/format/url/protocol/https/flavorParamId/301961/video.mp4") : null;
        public Uri ThumbnailImageUrl => IsKalturaProvider ? new Uri($"https://cdnsecakmi.kaltura.com/p/{PartnerId}/thumbnail/entry_id/{EntryId}/width/1366/height/768/format/png/filename/thumbnail.png") : null;
        public string BlockName { get; set; }
        public KalturaMediaEntry KalturaMediaData { get; set; }
        [JsonIgnore]
        public YoutubeMetadataModel YoutubeMicrodata { get; set; }
    }
}