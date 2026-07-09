using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Create market tag container for market tag properties
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class MarketContainerReferenceAttribute : Attribute, IDisplayMetadataProvider
    {
        protected string SpecialSiteId;
        private readonly ISettingRepository _settingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();

        public MarketContainerReferenceAttribute()
        {

        }
        public MarketContainerReferenceAttribute(string specialSiteId)
        {
            SpecialSiteId = specialSiteId;
        }

        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            try
            {
                var extendedMetadata = context.DisplayMetadata.AdditionalValues[ExtendedMetadata.ExtendedMetadataDisplayKey] as ExtendedMetadata;
                if (extendedMetadata == null)
                {
                    return;
                }

                var siteSetting = !string.IsNullOrWhiteSpace(SpecialSiteId)
                    ? _settingRepository.GetSiteSettingsForSite(new ContentReference(SpecialSiteId))
                    : _settingRepository.SiteSettings;
                var tagContainer = siteSetting?.MarketTagContainer;
                extendedMetadata.EditorConfiguration["roots"] = ContentReference.IsNullOrEmpty(tagContainer) ? new ContentReference[] { ContentReference.StartPage }
                    : new ContentReference[] { tagContainer };
            }
            catch (Exception e)
            {
                ServiceLocator.Current.GetInstance<IWebsiteLogger>().Error(e, "MarketContainer creator fail");
            }

        }
    }
}