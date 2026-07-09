using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier.PropertiesHandler
{
    /// <summary>
    /// Preventing property showing in edit mode of cms
    /// </summary>
    public class HideProperty : IMetadataDisplayHandler
    {
        public void ModifyMetadata(ExtendedMetadata extendedMetadata)
        {
            extendedMetadata.ShowForDisplay = false;
            extendedMetadata.ShowForEdit = false;
        }
    }
}
