using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors.PropertyValueList;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.UI.Rest;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using System.Collections.Generic;

namespace Ericsson.Website.EditorDescriptors
{
    [EditorDescriptorRegistration(TargetType = typeof(IEnumerable<string>), UIHint = "SeparatedString")]
    public class SeparatedStringEditorDescriptor : PropertyValueListEditorDescriptor<string>
    {
        public SeparatedStringEditorDescriptor(LocalizationService localizationService, IMetadataStoreModelCreator metadataStoreModelCreator,
            IHttpContextAccessor httpContextServiceAccessor, ServiceAccessor<MetadataHandlerRegistry> metadataHandlerRegistryAccessor, IValidationAttributeAdapterProvider validationAttributeAdapterProvider)
          : base(localizationService, metadataStoreModelCreator, httpContextServiceAccessor, metadataHandlerRegistryAccessor, validationAttributeAdapterProvider)
        {
            ClientEditingClass = "ericsson/editors/PropertySeparatedString";
        }
    }
}