using System;
using System.Collections.Generic;
using EPiServer;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using Ericsson.Core.WebApi.Models.Kaltura;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    // TODO: require minimum properties??? e.g. BackgroundImage
    public class HeroSectionModel
    {
        public string Title { get; set; }

        public string Preamble { get; set; }

        public ContentReference BackgroundImageLink { get; set; }

        public Url ButtonLink { get; set; }

        public string ButtonText { get; set; }

        public bool UseHeroH1 { get; set; }

        public Type BlockType { get; set; }

        public string BigHeroStyle { get; set; }
        
        public string KalturaVideoId { get; set; }
        public string AltText { get; set; }
        public string VideoManifestUrl { get; set; }
        public bool HasVideo => !string.IsNullOrWhiteSpace(KalturaVideoId);
        public IEnumerable<LinkItem> LinkItems { get; set; }
        public bool EnableQuickLinks { get; set; }
        public string Theme { get; set; }
        public KalturaMediaEntry KalturaMediaData { get; set; }
        public virtual bool IsEmpty()
        {
            if (string.IsNullOrEmpty(Title) &&
                string.IsNullOrEmpty(Preamble) &&
                BackgroundImageLink == null &&
                ButtonLink == null &&
                string.IsNullOrEmpty(ButtonText) &&
                UseHeroH1 == false &&
                BlockType == null &&
                string.IsNullOrEmpty(AltText))

                return true;

            return false;
        }
    }
}