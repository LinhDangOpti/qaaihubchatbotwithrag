using Ericsson.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
	public class VideoModel
	{
		public VideoModel()
		{
			ExtraData = new Dictionary<string, string>();
		}

		public Dictionary<string, string> ExtraData { get; set; }

		public string VideoProvider
		{
			get
			{
				return string.IsNullOrEmpty(EntryId) ? "youtube" : "kaltura";
			}
		}

		public int PartnerId { get; set; }

	    public int UiConfId { get; set; }

	    public string EntryId { get; set; }

		public string AdditionalScriptUrl
		{
			get
			{
				if(VideoProvider == "kaltura")
				{
					return string.Format("//cdnapisec.kaltura.com/p/{0}/embedPlaykitJs/uiconf_id/{1}", PartnerId, UiConfId);
				}
				return string.Empty;
			}
		}

		public string VideoFileUrl
		{
			get
			{
				if(VideoProvider == "kaltura")
				{
					return string.Format("//www.kaltura.com/p/{0}/sp/0/playManifest/entryId/{1}/format/applehttp/protocol/http/flavorParamId/{2}/video.mp4", PartnerId, EntryId, UiConfId);
				}
				return string.Empty;
			}
		}

		public string YoutubeUrl { get; set; }

		public string YoutubeID => UrlHelpers.GetYoutubeIdFromUrl(YoutubeUrl);

	}
}