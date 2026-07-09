using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Create contributor tag container for contributor tag properties
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class ContributorContainerReferenceAttribute : Attribute, IDisplayMetadataProvider
    {
        private readonly ISettingRepository _settingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();

        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            var extendedMetadata = context.DisplayMetadata.AdditionalValues[ExtendedMetadata.ExtendedMetadataDisplayKey] as ExtendedMetadata;
            if (extendedMetadata == null)
            {
                return;
            }

            var tagContainer = _settingRepository.SiteSettings?.ContributorTagContainer;
            extendedMetadata.EditorConfiguration["roots"] = ContentReference.IsNullOrEmpty(tagContainer) ? new ContentReference[] { ContentReference.StartPage }
                : new ContentReference[] { tagContainer };
        }
    }
}