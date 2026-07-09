using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier.PropertiesHandler
{
    /// <summary>
    /// Make property state to readonly
    /// </summary>
    public class ReadOnlyProperty : IMetadataDisplayHandler
    {
        public void ModifyMetadata(ExtendedMetadata extendedMetadata)
        {
            extendedMetadata.IsReadOnly = true;
        }
    }
}
