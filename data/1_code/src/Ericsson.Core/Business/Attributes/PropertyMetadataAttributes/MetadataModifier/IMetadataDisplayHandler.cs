using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier
{
    /// <summary>
    /// Handle display state of property
    /// </summary>
    public interface IMetadataDisplayHandler
    {
        void ModifyMetadata(ExtendedMetadata extendedMetadata);
    }
}
